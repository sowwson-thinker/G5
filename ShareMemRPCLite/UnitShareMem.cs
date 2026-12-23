using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace ShareMemRPCLite
{
    internal sealed class UnitShareMem : IDisposable
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint WaitForSingleObject(IntPtr handle, uint ms);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ResetEvent(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetEvent(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenEvent(uint desiredAccess, bool inheritHandle, string name);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll")]
        private static extern uint GetLastError();

        private const string ConnShareName = "GVision_Link_CShapeRPC";
        private const string ConnDoHandleName = "HANDLE_GVision_Link_DoJob";
        private const string ConnFinishHandleName = "HANDLE_GVision_Link_JobFinish";
        private const int ConnShareStrSize = 32768;

        public const string SplitKey = ";^";

        private readonly object runShareLock = new object();
        private readonly ReaderWriterLockSlim lifetimeLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
        private string serverProcessIdentity;
        private int serverGeneration;
        private readonly object receiveImageOnceLock = new object();
        private readonly HashSet<int> receiveImageOnceCamIds = new HashSet<int>();
        private readonly Dictionary<int, RpcChannelRuntime> rpcChannels = new Dictionary<int, RpcChannelRuntime>();
        private long rpcSequence;
        private MemoryMappedFile connMappedFile;
        private MemoryMappedViewAccessor connAccessor;
        private IntPtr connDoHandle = IntPtr.Zero;
        private IntPtr connFinishHandle = IntPtr.Zero;
        private Dictionary<int, SOneCamShareMem> runShareDic = new Dictionary<int, SOneCamShareMem>();
        private volatile bool isListenImage;
        private int needStartListenImageAndError;
        private bool disposed;

        public Func<int> LaunchGVisionAction { get; set; }

        public Func<bool> ReSendBitmapCamIndexFunc { get; set; }

        public bool HasBitmapCtl { get; set; }

        public string EXEPath { get; private set; }

        public ProtocolInfo ProtocolInfo { get; private set; }

        public DateTime LastWaitWriteOK { get; private set; } = DateTime.MinValue;

        public event EventHandler<ReceiveBitmapEventArgs> WhenReceiveBitmap;

        public event EventHandler<SharedImageFrameEventArgs> FrameReceived;

        private sealed class RpcChannelRuntime
        {
            public readonly object SyncRoot = new object();
            public string LateRequestId;
        }

        public UnitShareMem()
        {
            connMappedFile = MemoryMappedFile.CreateOrOpen(ConnShareName, RpcProtocol.ConnectionCapacity);
            connAccessor = connMappedFile.CreateViewAccessor();
        }

        public void Dispose()
        {
            lifetimeLock.EnterWriteLock();
            try
            {
            if (disposed)
            {
                return;
            }

            disposed = true;
            StopListenImage();
            DisposeRunShares();

            if (connAccessor != null)
            {
                connAccessor.Dispose();
                connAccessor = null;
            }

            if (connMappedFile != null)
            {
                connMappedFile.Dispose();
                connMappedFile = null;
            }

            CloseConnHandles();
            }
            finally { lifetimeLock.ExitWriteLock(); }
        }

        public GVisionRtnCode Init(out string exePath)
        {
            string identity = GetServerProcessIdentity();
            if (ProtocolInfo != null && !string.IsNullOrEmpty(identity) && identity == serverProcessIdentity)
            {
                exePath = EXEPath;
                return GVisionRtnCode.OK;
            }
            lifetimeLock.EnterWriteLock();
            try { return InitCore(out exePath, identity); }
            finally { lifetimeLock.ExitWriteLock(); }
        }

        private static string GetServerProcessIdentity()
        {
            foreach (Process process in Process.GetProcessesByName("GVision"))
            {
                using (process)
                {
                    try { return process.Id + ":" + process.StartTime.ToUniversalTime().Ticks; }
                    catch (InvalidOperationException) { }
                    catch (System.ComponentModel.Win32Exception) { }
                }
            }
            return string.Empty;
        }

        private GVisionRtnCode InitCore(out string exePath, string identity)
        {
            exePath = null;
            if (serverProcessIdentity != identity)
            {
                Interlocked.Increment(ref serverGeneration);
                ProtocolInfo = null;
                DisposeRunShares();
                CloseConnHandles();
                lock (rpcChannels) rpcChannels.Clear();
                serverProcessIdentity = identity;
            }

            if (connMappedFile == null)
            {
                connMappedFile = MemoryMappedFile.CreateOrOpen(ConnShareName, RpcProtocol.ConnectionCapacity);
            }

            if (connAccessor == null)
            {
                connAccessor = connMappedFile.CreateViewAccessor();
            }

            if (connDoHandle == IntPtr.Zero)
            {
                connDoHandle = OpenEvent(0x0002, false, ConnDoHandleName);
                if (connDoHandle == IntPtr.Zero)
                {
                    return GVisionRtnCode.NoFindGVision;
                }
            }

            if (connFinishHandle == IntPtr.Zero)
            {
                connFinishHandle = OpenEvent(0x1F0003, false, ConnFinishHandleName);
                if (connFinishHandle == IntPtr.Zero)
                {
                    return GVisionRtnCode.NoFindGVision;
                }
            }

            RpcCallResult<ProtocolInfo> protocolResult = Execute<object, ProtocolInfo>(
                "GetProtocolInfo", -1, new object(), 2000);
            if (!protocolResult.TransportSucceeded || protocolResult.Response == null)
            {
                return protocolResult.Status == RpcTransportStatus.VersionMismatch
                    ? GVisionRtnCode.VersionErr
                    : GVisionRtnCode.NoFindGVision;
            }

            if (protocolResult.Response.ProtocolVersion != RpcProtocol.ProtocolVersion)
            {
                return GVisionRtnCode.VersionErr;
            }

            ProtocolInfo = protocolResult.Response;

            exePath = ProtocolInfo.ExePath;
            EXEPath = exePath;
            GVisionRtnCode channelResult = CreateRunShareMem(ProtocolInfo.CameraChannels);
            if (channelResult != GVisionRtnCode.OK) ProtocolInfo = null;
            return channelResult;
        }

        public bool IsGVisionExist()
        {
            IntPtr handle = OpenEvent(0x1F0003, false, "Global\\GVisionPreventRepeatOpening");
            if (handle == IntPtr.Zero)
            {
                return false;
            }

            CloseHandle(handle);
            return true;
        }

        public GVisionRtnCode CheckAndInvokeGVision(int port = -1)
        {
            string exePath;
            GVisionRtnCode result = Init(out exePath);
            if (result != GVisionRtnCode.OK)
            {
                if (LaunchGVisionAction != null && LaunchGVisionAction() == 0)
                {
                    Thread.Sleep(1500);
                }

                result = Init(out exePath);
            }

            if (result == GVisionRtnCode.OK && ReSendBitmapCamIndexFunc != null)
            {
                ReSendBitmapCamIndexFunc();
            }

            return result;
        }

        public int WriteToShare(string value, int port = -1, bool canInvokeGVision = true)
        {
            MemoryMappedViewAccessor accessor;
            IntPtr doHandle;
            IntPtr finishHandle;
            int writeLength;
            long startPosition = 0;

            if (port >= 0 && runShareDic.ContainsKey(port))
            {
                accessor = runShareDic[port].RunAccessor;
                doHandle = runShareDic[port].RunDoHandle;
                finishHandle = runShareDic[port].RunFinishHandle;
                writeLength = runShareDic[port].StrSize;
            }
            else
            {
                accessor = connAccessor;
                doHandle = connDoHandle;
                finishHandle = connFinishHandle;
                writeLength = ConnShareStrSize;
                startPosition = 4;
            }

            if (accessor == null)
            {
                return -1;
            }

            byte[] bytes = new byte[writeLength];
            byte[] shortBytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
            Array.Copy(shortBytes, bytes, Math.Min(shortBytes.Length, bytes.Length));
            accessor.WriteArray(startPosition, bytes, 0, bytes.Length);

            bool resetOk = ResetEvent(finishHandle);
            bool setOk = SetEvent(doHandle);
            if (resetOk && setOk)
            {
                return 0;
            }

            if (canInvokeGVision)
            {
                GVisionRtnCode invokeResult = CheckAndInvokeGVision(port);
                if (invokeResult == GVisionRtnCode.OK)
                {
                    return WriteToShare(value, port, false);
                }
            }

            return 4;
        }

        public GVisionRtnCode WaitWriteOK(uint timeMs = 200, int port = -1)
        {
            if (port >= 0 && !runShareDic.ContainsKey(port))
            {
                return GVisionRtnCode.NoFindGVision;
            }

            uint waitResult = port >= 0
                ? WaitForSingleObject(runShareDic[port].RunFinishHandle, timeMs)
                : WaitForSingleObject(connFinishHandle, timeMs);

            if (waitResult != 0)
            {
                uint error = GetLastError();
                if (error == 1008)
                {
                    return GVisionRtnCode.NoFindGVision;
                }
                return GVisionRtnCode.TimeOut;
            }

            LastWaitWriteOK = DateTime.Now;
            return GVisionRtnCode.OK;
        }

        public int ReadShare(out SConnShare value, int port = -1)
        {
            value = new SConnShare();

            MemoryMappedViewAccessor accessor;
            int size;
            long startPosition = 0;

            if (port >= 0 && runShareDic.ContainsKey(port))
            {
                accessor = runShareDic[port].RunAccessor;
                size = runShareDic[port].StrSize;
            }
            else
            {
                accessor = connAccessor;
                size = ConnShareStrSize;
                startPosition = 4;
            }

            if (accessor == null)
            {
                return -1;
            }

            value.HeatBeat = accessor.ReadInt32(0);
            byte[] bytes = new byte[size];
            accessor.ReadArray(startPosition, bytes, 0, bytes.Length);
            value.ConnStr = Encoding.UTF8.GetString(bytes).Trim('\0');
            return 0;
        }

        public int StartListenImage()
        {
            if (isListenImage)
            {
                return -2;
            }

            Dictionary<int, SOneCamShareMem> shareMap = GetRunShareDic();
            if (shareMap == null || shareMap.Count == 0)
            {
                needStartListenImageAndError++;
                return -1;
            }

            needStartListenImageAndError = 0;
            isListenImage = true;
            foreach (int key in shareMap.Keys)
            {
                int port = key;
                Thread imageThread = new Thread(() => ListenImageLoop(port))
                {
                    IsBackground = true,
                    Priority = ThreadPriority.AboveNormal,
                };
                imageThread.Start();
            }

            return 0;
        }

        public int CheckStartListenImage()
        {
            if (HasBitmapCtl && !isListenImage)
            {
                return StartListenImage();
            }
            return 0;
        }

        public void StopListenImage()
        {
            isListenImage = false;
            lock (receiveImageOnceLock)
            {
                receiveImageOnceCamIds.Clear();
            }
        }

        public RpcCallResult<TResponse> Execute<TRequest, TResponse>(
            string operation,
            int port,
            TRequest request,
            int timeoutMs)
        {
            if (operation != "GetProtocolInfo")
            {
                string ignored;
                GVisionRtnCode ready = Init(out ignored);
                if (ready != GVisionRtnCode.OK)
                    return RpcCallResult<TResponse>.Failure(
                        ready == GVisionRtnCode.VersionErr ? RpcTransportStatus.VersionMismatch : RpcTransportStatus.Unavailable,
                        GetOrCreateRequestId(request), ready == GVisionRtnCode.VersionErr ? "V1801" : "V1802",
                        "CameraShow 尚未建立有效的 V2 连接；业务命令未发送。");
            }
            lifetimeLock.EnterReadLock();
            try { return ExecuteCore<TRequest, TResponse>(operation, port, request, timeoutMs); }
            finally { lifetimeLock.ExitReadLock(); }
        }

        private RpcCallResult<TResponse> ExecuteCore<TRequest, TResponse>(
            string operation, int port, TRequest request, int timeoutMs)
        {
            string requestId = GetOrCreateRequestId(request);
            if (string.IsNullOrWhiteSpace(operation))
            {
                return RpcCallResult<TResponse>.Failure(
                    RpcTransportStatus.InvalidData, requestId, "V1803", "RPC operation 不能为空。");
            }

            MemoryMappedViewAccessor accessor;
            IntPtr doHandle;
            IntPtr finishHandle;
            int capacity;
            if (!TryGetChannel(port, out accessor, out doHandle, out finishHandle, out capacity))
            {
                return RpcCallResult<TResponse>.Failure(
                    RpcTransportStatus.Unavailable, requestId, "V1802", "CameraShow RPC 通道不可用。");
            }

            RpcChannelRuntime channel = GetRpcChannel(port);
            var totalWait = Stopwatch.StartNew();
            if (!Monitor.TryEnter(channel.SyncRoot, Math.Max(1, timeoutMs)))
                return RpcCallResult<TResponse>.Failure(RpcTransportStatus.Busy, requestId, "V1102", "同相机通道忙，命令未发送。");
            try
            {
                if (!string.IsNullOrEmpty(channel.LateRequestId))
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.Busy, requestId, "V1802", "该相机通道正在等待并丢弃迟到响应。");
                }

                var envelope = new RpcRequestEnvelope
                {
                    RequestId = requestId,
                    Operation = operation,
                    TimeoutMs = Math.Max(1, timeoutMs),
                    PayloadJson = JsonConvert.SerializeObject(request),
                };

                byte[] payload = RpcProtocolCodec.SerializeEnvelope(envelope);
                if (payload.Length > capacity - RpcProtocol.CommandHeaderSize)
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.PayloadTooLarge, requestId, "V1803", "RPC 请求负载超过共享内存容量。");
                }

                long sequence = Interlocked.Increment(ref rpcSequence);
                if (finishHandle == IntPtr.Zero || doHandle == IntPtr.Zero || !ResetEvent(finishHandle))
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.Unavailable, requestId, "V1802", "CameraShow RPC 事件句柄不可用。");
                }

                try
                {
                    RpcProtocolCodec.WriteMessage(accessor, capacity, sequence, RpcMessageType.Request, payload);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.PayloadTooLarge, requestId, "V1803", ex.Message);
                }
                catch (Exception ex)
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.InvalidData, requestId, "V1803", ex.Message);
                }

                if (!SetEvent(doHandle))
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.Unavailable, requestId, "V1802", "CameraShow RPC 请求事件触发失败。");
                }

                var stopwatch = Stopwatch.StartNew();
                uint waitResult = WaitForSingleObject(finishHandle, (uint)Math.Max(1, timeoutMs - totalWait.ElapsedMilliseconds));
                if (waitResult != 0)
                {
                    channel.LateRequestId = requestId;
                    StartDiscardLateResponse(port, channel, accessor, finishHandle, capacity, requestId);
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.Timeout, requestId, "V1802", "CameraShow RPC 请求超时；命令不会自动重发。");
                }

                return ReadResponse<TResponse>(accessor, capacity, sequence, operation, requestId, stopwatch.ElapsedMilliseconds);
            }
            finally { Monitor.Exit(channel.SyncRoot); }
        }

        public SharedImageFrame ReadImageById(int cameraId, string imageId)
        {
            if (string.IsNullOrWhiteSpace(imageId))
            {
                throw new ArgumentException("ImageId 不能为空。", "imageId");
            }

            SOneCamShareMem share;
            lock (runShareLock)
            {
                if (!runShareDic.TryGetValue(cameraId, out share) || share.ImageAccessor == null)
                {
                    throw new InvalidOperationException("指定相机的图像共享内存不可用。");
                }

                SharedImageFrame frame;
                string error;
                if (!TryReadImageFrame(share, imageId, out frame, out error))
                {
                    throw new InvalidOperationException(error);
                }
                return frame;
            }
        }

        public void ReceiveImageOnce(int camId)
        {
            if (camId < 0)
            {
                return;
            }

            lock (receiveImageOnceLock)
            {
                receiveImageOnceCamIds.Add(camId);
            }
        }

        private bool TryConsumeReceiveImageOnce(int camId)
        {
            lock (receiveImageOnceLock)
            {
                return receiveImageOnceCamIds.Remove(camId);
            }
        }

        private GVisionRtnCode RetryInit()
        {
            string exePath;
            GVisionRtnCode result = GVisionRtnCode.NoDefine;
            for (int i = 0; i < 4; i++)
            {
                result = Init(out exePath);
                if (result == GVisionRtnCode.OK)
                {
                    break;
                }
                Thread.Sleep(200);
            }
            return result;
        }

        private bool IsGetVersionOK(int port = -1)
        {
            WriteToShare("GetVersion", port, false);
            GVisionRtnCode waitResult = WaitWriteOK(200, port);
            if (waitResult == GVisionRtnCode.OK)
            {
                return true;
            }

            SConnShare conn;
            ReadShare(out conn, port);
            return !string.IsNullOrWhiteSpace(conn.ConnStr) && conn.ConnStr.StartsWith("V", StringComparison.Ordinal);
        }

        private GVisionRtnCode CreateRunShareMem(string[] tokens)
        {
            DisposeRunShares();

            var tempCamMsg = new Dictionary<int, Tuple<int, int, int>>();
            var bindCamImage = new Dictionary<int, int>();

            for (int i = 0; i < tokens.Length / 3; i++)
            {
                ShareMemPrmType type;
                if (!Enum.TryParse(tokens[3 * i], true, out type))
                {
                    type = ShareMemPrmType.Null;
                }

                string order = tokens[3 * i + 1];
                int length;
                int.TryParse(tokens[3 * i + 2], out length);

                int cam = 0;
                if (type == ShareMemPrmType.Image)
                {
                    if (order.Contains(",") || order.Contains("'"))
                    {
                        string[] splitC = order.Split(new[] { ',', '\'' }, StringSplitOptions.RemoveEmptyEntries);
                        int mainCam;
                        if (int.TryParse(splitC[0], out mainCam))
                        {
                            cam = mainCam;
                            for (int j = 1; j < splitC.Length; j++)
                            {
                                int bindCam;
                                if (int.TryParse(splitC[j], out bindCam))
                                {
                                    bindCamImage[bindCam] = mainCam;
                                }
                            }
                        }
                    }
                    else
                    {
                        int.TryParse(order, out cam);
                    }
                }
                else if (type == ShareMemPrmType.String)
                {
                    int.TryParse(order, out cam);
                }

                if (!tempCamMsg.ContainsKey(cam))
                {
                    tempCamMsg[cam] = Tuple.Create(0, 0, 0);
                }

                Tuple<int, int, int> current = tempCamMsg[cam];
                if (type == ShareMemPrmType.Image)
                {
                    int imageBindCam = bindCamImage.ContainsKey(cam) ? bindCamImage[cam] : cam;
                    tempCamMsg[cam] = Tuple.Create(current.Item1, imageBindCam, length);
                }
                else if (type == ShareMemPrmType.String)
                {
                    tempCamMsg[cam] = Tuple.Create(length, current.Item2, current.Item3);
                }
            }

            lock (runShareLock)
            {
                foreach (KeyValuePair<int, Tuple<int, int, int>> item in tempCamMsg)
                {
                    int cam = item.Key;
                    int strLength = item.Value.Item1;
                    int imageBindCam = item.Value.Item2;
                    int imageSize = item.Value.Item3;

                    if (imageBindCam == cam)
                    {
                        runShareDic[cam] = new SOneCamShareMem(strLength, cam, imageSize);
                    }
                    else if (runShareDic.ContainsKey(imageBindCam))
                    {
                        SOneCamShareMem source = runShareDic[imageBindCam];
                        runShareDic[cam] = new SOneCamShareMem(strLength, cam, source.ImgSize, source.ImageMappedFile, source.ImageAccessor);
                    }
                    else
                    {
                        runShareDic[cam] = new SOneCamShareMem(strLength, cam, imageSize);
                    }
                }
            }

            return GVisionRtnCode.OK;
        }

        private Dictionary<int, SOneCamShareMem> GetRunShareDic()
        {
            lock (runShareLock)
            {
                return runShareDic.ToDictionary(pair => pair.Key, pair => pair.Value);
            }
        }

        private GVisionRtnCode CreateRunShareMem(IList<RpcCameraChannelInfo> channels)
        {
            DisposeRunShares();
            if (channels == null)
            {
                return GVisionRtnCode.DataLose;
            }

            lock (runShareLock)
            {
                foreach (RpcCameraChannelInfo channel in channels)
                {
                    if (channel == null || channel.CameraId < 0
                        || channel.CommandCapacity != RpcProtocol.CommandCapacity
                        || channel.ImageCapacity <= RpcProtocol.ImageGlobalHeaderSize)
                    {
                        return GVisionRtnCode.DataLose;
                    }

                    runShareDic[channel.CameraId] = new SOneCamShareMem(
                        channel.CommandCapacity, channel.CameraId, channel.ImageCapacity);
                }
            }
            return GVisionRtnCode.OK;
        }

        private RpcChannelRuntime GetRpcChannel(int port)
        {
            lock (rpcChannels)
            {
                RpcChannelRuntime channel;
                if (!rpcChannels.TryGetValue(port, out channel))
                {
                    channel = new RpcChannelRuntime();
                    rpcChannels[port] = channel;
                }
                return channel;
            }
        }

        private bool TryGetChannel(
            int port,
            out MemoryMappedViewAccessor accessor,
            out IntPtr doHandle,
            out IntPtr finishHandle,
            out int capacity)
        {
            accessor = null;
            doHandle = IntPtr.Zero;
            finishHandle = IntPtr.Zero;
            capacity = 0;
            if (port < 0)
            {
                accessor = connAccessor;
                doHandle = connDoHandle;
                finishHandle = connFinishHandle;
                capacity = RpcProtocol.ConnectionCapacity;
                return accessor != null && doHandle != IntPtr.Zero && finishHandle != IntPtr.Zero;
            }

            lock (runShareLock)
            {
                SOneCamShareMem share;
                if (!runShareDic.TryGetValue(port, out share))
                {
                    return false;
                }
                accessor = share.RunAccessor;
                doHandle = share.RunDoHandle;
                finishHandle = share.RunFinishHandle;
                capacity = share.StrSize;
                return accessor != null && doHandle != IntPtr.Zero && finishHandle != IntPtr.Zero;
            }
        }

        private static string GetOrCreateRequestId<TRequest>(TRequest request)
        {
            if (request != null)
            {
                var property = request.GetType().GetProperty("RequestId");
                if (property != null && property.PropertyType == typeof(string) && property.CanRead)
                {
                    string current = property.GetValue(request, null) as string;
                    Guid parsed;
                    if (Guid.TryParse(current, out parsed))
                    {
                        string normalized = parsed.ToString("N");
                        if (property.CanWrite)
                        {
                            property.SetValue(request, normalized, null);
                        }
                        return normalized;
                    }

                    string generated = Guid.NewGuid().ToString("N");
                    if (property.CanWrite)
                    {
                        property.SetValue(request, generated, null);
                    }
                    return generated;
                }
            }
            return Guid.NewGuid().ToString("N");
        }

        private RpcCallResult<TResponse> ReadResponse<TResponse>(
            MemoryMappedViewAccessor accessor,
            int capacity,
            long expectedSequence,
            string operation,
            string requestId,
            long clientElapsedMs)
        {
            RpcCommandHeader header;
            byte[] payload;
            string error;
            if (!RpcProtocolCodec.TryReadMessage(
                accessor, capacity, RpcMessageType.Response, out header, out payload, out error))
            {
                RpcTransportStatus status = header.ProtocolVersion != 0
                    && header.ProtocolVersion != RpcProtocol.ProtocolVersion
                    ? RpcTransportStatus.VersionMismatch
                    : RpcTransportStatus.InvalidData;
                return RpcCallResult<TResponse>.Failure(status, requestId,
                    status == RpcTransportStatus.VersionMismatch ? "V1801" : "V1803", error);
            }
            if (header.Sequence != expectedSequence)
            {
                return RpcCallResult<TResponse>.Failure(
                    RpcTransportStatus.InvalidData, requestId, "V1803", "RPC 响应 Sequence 与请求不一致。");
            }

            RpcResponseEnvelope response;
            try
            {
                response = RpcProtocolCodec.DeserializeEnvelope<RpcResponseEnvelope>(payload);
            }
            catch (Exception ex)
            {
                return RpcCallResult<TResponse>.Failure(
                    RpcTransportStatus.InvalidData, requestId, "V1803", "RPC 响应 JSON 无效：" + ex.Message);
            }

            if (response == null
                || response.ProtocolVersion != RpcProtocol.ProtocolVersion
                || !string.Equals(response.RequestId, requestId, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(response.Operation, operation, StringComparison.Ordinal))
            {
                return RpcCallResult<TResponse>.Failure(
                    RpcTransportStatus.InvalidData, requestId, "V1803", "RPC 响应关联字段不匹配。");
            }

            TResponse body = default(TResponse);
            if (response.TransportSucceeded && !string.IsNullOrWhiteSpace(response.PayloadJson))
            {
                try
                {
                    body = JsonConvert.DeserializeObject<TResponse>(response.PayloadJson);
                }
                catch (Exception ex)
                {
                    return RpcCallResult<TResponse>.Failure(
                        RpcTransportStatus.InvalidData, requestId, "V1803", "RPC 业务结果 JSON 无效：" + ex.Message);
                }
            }

            return new RpcCallResult<TResponse>
            {
                Status = response.TransportSucceeded ? RpcTransportStatus.Success : RpcTransportStatus.InvalidData,
                TransportSucceeded = response.TransportSucceeded,
                RequestId = response.RequestId,
                ErrorCode = response.ErrorCode ?? string.Empty,
                ErrorMessage = response.ErrorMessage ?? string.Empty,
                ElapsedMs = response.ElapsedMs > 0 ? response.ElapsedMs : clientElapsedMs,
                Response = body,
            };
        }

        private void StartDiscardLateResponse(
            int port,
            RpcChannelRuntime channel,
            MemoryMappedViewAccessor accessor,
            IntPtr finishHandle,
            int capacity,
            string requestId)
        {
            int generation = serverGeneration;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                while (!disposed && generation == serverGeneration)
                {
                    if (WaitForSingleObject(finishHandle, 1000) != 0)
                    {
                        continue;
                    }

                    lifetimeLock.EnterReadLock();
                    try
                    {
                    if (disposed || generation != serverGeneration) return;
                    RpcCommandHeader header;
                    byte[] payload;
                    string error;
                    string responseRequestId = null;
                    if (RpcProtocolCodec.TryReadMessage(
                        accessor, capacity, RpcMessageType.Response, out header, out payload, out error))
                    {
                        try
                        {
                            RpcResponseEnvelope response = RpcProtocolCodec.DeserializeEnvelope<RpcResponseEnvelope>(payload);
                            responseRequestId = response == null ? null : response.RequestId;
                        }
                        catch
                        {
                        }
                    }

                    if (string.Equals(responseRequestId, requestId, StringComparison.OrdinalIgnoreCase))
                    {
                        lock (channel.SyncRoot)
                        {
                            if (string.Equals(channel.LateRequestId, requestId, StringComparison.OrdinalIgnoreCase))
                            {
                                channel.LateRequestId = null;
                            }
                        }
                        return;
                    }
                    }
                    catch (ObjectDisposedException) { return; }
                    finally { lifetimeLock.ExitReadLock(); }
                }
            });
        }

        private void DisposeRunShares()
        {
            lock (runShareLock)
            {
                foreach (SOneCamShareMem share in runShareDic.Values)
                {
                    share.Dispose();
                }
                runShareDic.Clear();
            }
        }

        private void CloseConnHandles()
        {
            if (connDoHandle != IntPtr.Zero)
            {
                CloseHandle(connDoHandle);
                connDoHandle = IntPtr.Zero;
            }

            if (connFinishHandle != IntPtr.Zero)
            {
                CloseHandle(connFinishHandle);
                connFinishHandle = IntPtr.Zero;
            }
        }

        private void ListenImageLoop(int port)
        {
            while (isListenImage)
            {
                SOneCamShareMem share;
                lock (runShareLock)
                {
                    if (!runShareDic.TryGetValue(port, out share)
                        || share.ImageFinishHandle == IntPtr.Zero
                        || share.ImageAccessor == null)
                    {
                        share = null;
                    }
                }

                if (share == null)
                {
                    Thread.Sleep(20);
                    continue;
                }

                uint waitResult = WaitForSingleObject(share.ImageFinishHandle, 20);
                bool receiveOnce = TryConsumeReceiveImageOnce(port);
                bool hasFrameSubscriber = FrameReceived != null;
                bool hasBitmapSubscriber = WhenReceiveBitmap != null;
                bool shouldRead = receiveOnce
                    || (waitResult == 0 && HasBitmapCtl && (hasFrameSubscriber || hasBitmapSubscriber));
                if (!shouldRead)
                {
                    Thread.Sleep(5);
                    continue;
                }

                SharedImageFrame frame = null;
                bool retryReceiveOnce = false;
                lock (runShareLock)
                {
                    SOneCamShareMem currentShare;
                    if (runShareDic.TryGetValue(port, out currentShare)
                        && ReferenceEquals(currentShare, share)
                        && currentShare.ImageAccessor != null)
                    {
                        string readError;
                        TryReadImageFrame(currentShare, null, out frame, out readError);
                    }
                    else
                    {
                        retryReceiveOnce = receiveOnce;
                    }
                }

                if (retryReceiveOnce)
                {
                    ReceiveImageOnce(port);
                }

                if (frame != null)
                {
                    EventHandler<SharedImageFrameEventArgs> frameHandler = FrameReceived;
                    if (frameHandler != null)
                    {
                        frameHandler(this, new SharedImageFrameEventArgs(frame));
                    }

                    EventHandler<ReceiveBitmapEventArgs> handler = WhenReceiveBitmap;
                    if (handler != null)
                    {
                        Bitmap bitmap = CreateBitmap(frame);
                        if (bitmap != null)
                        {
                            handler(this, new ReceiveBitmapEventArgs(port, bitmap));
                        }
                    }
                }

                Thread.Sleep(5);
            }
        }

        private static bool TryReadImageFrame(
            SOneCamShareMem share,
            string expectedImageId,
            out SharedImageFrame frame,
            out string error)
        {
            frame = null;
            error = string.Empty;
            MemoryMappedViewAccessor accessor = share.ImageAccessor;
            if (accessor.ReadUInt32(0) != RpcProtocol.ImageMagic
                || accessor.ReadUInt16(4) != RpcProtocol.ProtocolVersion
                || accessor.ReadUInt16(6) != RpcProtocol.ImageGlobalHeaderSize
                || accessor.ReadUInt16(8) != RpcProtocol.ImageSlotHeaderSize
                || accessor.ReadUInt16(10) != RpcProtocol.ImageSlotCount)
            {
                error = "图像共享内存协议头不匹配。";
                return false;
            }

            int slotCapacity = accessor.ReadInt32(12);
            if (slotCapacity <= 0
                || RpcProtocol.ImageGlobalHeaderSize
                    + RpcProtocol.ImageSlotCount * (RpcProtocol.ImageSlotHeaderSize + (long)slotCapacity)
                    > accessor.Capacity)
            {
                error = "图像共享内存槽容量非法。";
                return false;
            }

            for (int attempt = 0; attempt < 2; attempt++)
            {
                long publishedBefore = accessor.ReadInt64(24);
                int activeSlot = accessor.ReadInt32(16);
                int selectedSlot = -1;
                if (string.IsNullOrWhiteSpace(expectedImageId))
                {
                    selectedSlot = activeSlot;
                }
                else
                {
                    for (int slot = 0; slot < RpcProtocol.ImageSlotCount; slot++)
                    {
                        long slotOffset = GetImageSlotOffset(slot, slotCapacity);
                        string slotImageId = RpcProtocolCodec.ReadFixedAscii(accessor, slotOffset + 8, 32);
                        if (string.Equals(slotImageId, expectedImageId, StringComparison.OrdinalIgnoreCase))
                        {
                            selectedSlot = slot;
                            break;
                        }
                    }
                }

                if (selectedSlot < 0 || selectedSlot >= RpcProtocol.ImageSlotCount)
                {
                    error = "未找到指定 ImageId 的结果帧。";
                    return false;
                }

                long offset = GetImageSlotOffset(selectedSlot, slotCapacity);
                long sequence = accessor.ReadInt64(offset);
                string imageId = RpcProtocolCodec.ReadFixedAscii(accessor, offset + 8, 32);
                string requestId = RpcProtocolCodec.ReadFixedAscii(accessor, offset + 40, 32);
                long timestamp = accessor.ReadInt64(offset + 72);
                int cameraId = accessor.ReadInt32(offset + 80);
                int width = accessor.ReadInt32(offset + 84);
                int height = accessor.ReadInt32(offset + 88);
                int stride = accessor.ReadInt32(offset + 92);
                SharedPixelFormat pixelFormat = (SharedPixelFormat)accessor.ReadInt32(offset + 96);
                int payloadLength = accessor.ReadInt32(offset + 100);
                SharedImageFlags flags = (SharedImageFlags)accessor.ReadInt32(offset + 104);

                int expectedStride = pixelFormat == SharedPixelFormat.Mono8
                    ? width
                    : pixelFormat == SharedPixelFormat.Bgr24 ? width * 3 : -1;
                if (sequence <= 0 || string.IsNullOrWhiteSpace(imageId)
                    || width <= 0 || height <= 0 || stride != expectedStride
                    || payloadLength != stride * height || payloadLength > slotCapacity)
                {
                    error = "图像槽元数据或像素长度非法。";
                    return false;
                }

                byte[] pixels = new byte[payloadLength];
                accessor.ReadArray(offset + RpcProtocol.ImageSlotHeaderSize, pixels, 0, pixels.Length);
                long publishedAfter = accessor.ReadInt64(24);
                if (publishedBefore != publishedAfter || sequence != accessor.ReadInt64(offset)
                    || imageId != RpcProtocolCodec.ReadFixedAscii(accessor, offset + 8, 32))
                {
                    continue;
                }

                // 预览只复制，不解除业务结果帧保护；仅精确读取才确认消费。
                if (!string.IsNullOrWhiteSpace(expectedImageId))
                    accessor.Write(offset + 108, sequence);
                frame = new SharedImageFrame
                {
                    Sequence = sequence,
                    ImageId = imageId,
                    RequestId = requestId,
                    TimestampUnixUs = timestamp,
                    CameraId = cameraId,
                    Width = width,
                    Height = height,
                    Stride = stride,
                    PixelFormat = pixelFormat,
                    Flags = flags,
                    Pixels = pixels,
                };
                return true;
            }

            error = "图像发布序列在复制过程中发生变化。";
            return false;
        }

        private static long GetImageSlotOffset(int slot, int slotCapacity)
        {
            return RpcProtocol.ImageGlobalHeaderSize
                + slot * (RpcProtocol.ImageSlotHeaderSize + (long)slotCapacity);
        }

        private static Bitmap CreateBitmap(SharedImageFrame frame)
        {
            if (frame == null || frame.Pixels == null)
            {
                return null;
            }

            return frame.PixelFormat == SharedPixelFormat.Mono8
                ? CreateBitmapFromMono8(frame.Pixels, frame.Width, frame.Height)
                : frame.PixelFormat == SharedPixelFormat.Bgr24
                    ? CreateBitmapFromBgr(frame.Pixels, frame.Width, frame.Height)
                    : null;
        }

        private static Bitmap CreateBitmapFromMono8(byte[] bytes, int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
            ColorPalette palette = bitmap.Palette;
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i);
            }
            bitmap.Palette = palette;

            BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
            try
            {
                for (int y = 0; y < height; y++)
                {
                    Marshal.Copy(bytes, y * width, IntPtr.Add(bitmapData.Scan0, y * bitmapData.Stride), width);
                }
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }
            return bitmap;
        }

        private static Bitmap CreateBitmapFromBgr(byte[] bytes, int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int sourceStride = width * 3;
            try
            {
                for (int y = 0; y < height; y++)
                {
                    IntPtr targetRow = IntPtr.Add(bitmapData.Scan0, y * bitmapData.Stride);
                    Marshal.Copy(bytes, y * sourceStride, targetRow, sourceStride);
                }
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            return bitmap;
        }
    }
}
