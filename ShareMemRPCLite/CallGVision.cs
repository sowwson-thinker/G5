using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ShareMemRPCLite
{
    public sealed class CallGVision : IDisposable
    {
        public const string Version = "V2.0.0 [Lite]";
        private readonly Dictionary<string, int> camAliasIdDic = new Dictionary<string, int>();
        private readonly Dictionary<EventHandler<ImageReceivedEventArgs>, EventHandler<ReceiveBitmapEventArgs>> imageEventBridgeMap =
            new Dictionary<EventHandler<ImageReceivedEventArgs>, EventHandler<ReceiveBitmapEventArgs>>();
        private readonly object imageEventLock = new object();
        private readonly object pendingLegacyLock = new object();
        private readonly Dictionary<int, PendingLegacyCall> pendingLegacyCalls = new Dictionary<int, PendingLegacyCall>();
        private int receiveBitmapEventNum;
        private bool disposed;

        private sealed class PendingLegacyCall
        {
            public readonly ManualResetEvent Completed = new ManualResetEvent(false);
            public GVisionRtnCode Code;
            public string ResultText;
        }

        public CallGVision(bool isInvokeGVision = true)
        {
            if (isInvokeGVision)
            {
                ShareMemBaseMgr.Ins.ShareMem.IsGVisionExist();
            }

            RpcFuncServer.Ins = new RpcFuncServer();
        }

        public uint TimeoutMs { get; set; } = 3000;

        [Obsolete("协议 V2 禁止自动重放业务命令；保留该属性仅用于源码兼容。")]
        public uint LinkErrRepeatNum { get; set; } = 0;

        public RpcFuncServer m_FuncServer
        {
            get { return RpcFuncServer.Ins; }
        }

        public string GVisionExePath
        {
            get { return ShareMemBaseMgr.Ins.GVisinoEXEPath ?? ShareMemBaseMgr.Ins.ShareMem.EXEPath; }
        }

        /// <summary>
        /// 获取连接建立时由 CameraShow 返回的 V2 协议信息。
        /// </summary>
        public ProtocolInfo ProtocolInfo
        {
            get { return ShareMemBaseMgr.Ins.ShareMem.ProtocolInfo; }
        }

        public bool IsGVisionExist
        {
            get { return ShareMemBaseMgr.Ins.ShareMem.IsGVisionExist(); }
        }

        public event EventHandler<ReceiveBitmapEventArgs> WhenReceiveBitmap
        {
            add
            {
                ShareMemBaseMgr.Ins.ShareMem.HasBitmapCtl = true;
                ShareMemBaseMgr.Ins.ShareMem.WhenReceiveBitmap += value;
                receiveBitmapEventNum++;
                if (receiveBitmapEventNum == 1)
                {
                    ShareMemBaseMgr.Ins.ShareMem.StartListenImage();
                }
            }
            remove
            {
                ShareMemBaseMgr.Ins.ShareMem.WhenReceiveBitmap -= value;
                receiveBitmapEventNum = Math.Max(0, receiveBitmapEventNum - 1);
                if (receiveBitmapEventNum == 0)
                {
                    ShareMemBaseMgr.Ins.ShareMem.HasBitmapCtl = false;
                    ShareMemBaseMgr.Ins.ShareMem.StopListenImage();
                }
            }
        }

        // New UI-friendly image event: subscribers receive Bitmap directly in args.
        public event EventHandler<ImageReceivedEventArgs> ImageReceived
        {
            add
            {
                if (value == null)
                {
                    return;
                }

                EventHandler<ReceiveBitmapEventArgs> bridge = (sender, args) =>
                {
                    value(sender, new ImageReceivedEventArgs(args.Image, args.CamID));
                };

                lock (imageEventLock)
                {
                    imageEventBridgeMap[value] = bridge;
                }

                WhenReceiveBitmap += bridge;
            }
            remove
            {
                if (value == null)
                {
                    return;
                }

                EventHandler<ReceiveBitmapEventArgs> bridge = null;
                lock (imageEventLock)
                {
                    if (imageEventBridgeMap.ContainsKey(value))
                    {
                        bridge = imageEventBridgeMap[value];
                        imageEventBridgeMap.Remove(value);
                    }
                }

                if (bridge != null)
                {
                    WhenReceiveBitmap -= bridge;
                }
            }
        }

        public event EventHandler<EventArgs> WhenInvokeGVision
        {
            add { ShareMemBaseMgr.Ins.WhenInvokeGVision += value; }
            remove { ShareMemBaseMgr.Ins.WhenInvokeGVision -= value; }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            if (RpcFuncServer.Ins != null)
            {
                RpcFuncServer.Ins.Dispose();
                RpcFuncServer.Ins = null;
            }
        }

        public bool RegistRpcFunc(FuncProcessorWithOut func, string startWith)
        {
            return m_FuncServer.RegistFunc(func, startWith);
        }

        public void ReceiveShowImageOnce(int camId)
        {
            ShareMemBaseMgr.Ins.ShareMem.ReceiveImageOnce(camId);
        }

        public event EventHandler<SharedImageFrameEventArgs> FrameReceived
        {
            add
            {
                ShareMemBaseMgr.Ins.ShareMem.HasBitmapCtl = true;
                ShareMemBaseMgr.Ins.ShareMem.FrameReceived += value;
                receiveBitmapEventNum++;
                if (receiveBitmapEventNum == 1)
                {
                    ShareMemBaseMgr.Ins.ShareMem.StartListenImage();
                }
            }
            remove
            {
                ShareMemBaseMgr.Ins.ShareMem.FrameReceived -= value;
                receiveBitmapEventNum = Math.Max(0, receiveBitmapEventNum - 1);
                if (receiveBitmapEventNum == 0)
                {
                    ShareMemBaseMgr.Ins.ShareMem.HasBitmapCtl = false;
                    ShareMemBaseMgr.Ins.ShareMem.StopListenImage();
                }
            }
        }

        public bool SetReceiveBitmapCamIndex(int camId, bool isAllowReceive)
        {
            return ShareMemBaseMgr.Ins.SetReceiveBitmapCamIndex(camId, isAllowReceive);
        }

        public bool UpdateBitmapCamIndex()
        {
            return ShareMemBaseMgr.Ins.ReSendBitmapCamIndex();
        }

        public bool SetCameraAlias(int camId, string name)
        {
            camAliasIdDic[name] = camId;
            return true;
        }

        public int CheckStartListenImage()
        {
            return ShareMemBaseMgr.Ins.ShareMem.CheckStartListenImage();
        }

        public GVisionRtnCode CheckAndInvokeGVision()
        {
            return ShareMemBaseMgr.Ins.ShareMem.CheckAndInvokeGVision(-1);
        }

        public RpcCallResult<TResponse> Execute<TRequest, TResponse>(
            string operation,
            int cameraPort,
            TRequest request,
            int timeoutMs)
        {
            if (disposed)
            {
                throw new ObjectDisposedException("CallGVision");
            }

            return ShareMemBaseMgr.Ins.ShareMem.Execute<TRequest, TResponse>(
                operation, cameraPort, request, timeoutMs);
        }

        public SharedImageFrame ReadImageById(int cameraId, string imageId)
        {
            if (disposed)
            {
                throw new ObjectDisposedException("CallGVision");
            }

            return ShareMemBaseMgr.Ins.ShareMem.ReadImageById(cameraId, imageId);
        }

        public GVisionRtnCode RunAndWaitRst(string tabName, int portOrCam, out SGVisionRtn cvRst,
            params Tuple<string, string>[] prms)
        {
            ShareMemBaseMgr.Ins.ShareMem.CheckStartListenImage();
            RpcCallResult<SGVisionRtn> result = Execute<RunScriptRequest, SGVisionRtn>(
                "RunScript", portOrCam, CreateRunScriptRequest(tabName, prms), (int)TimeoutMs);
            if (!result.TransportSucceeded || result.Response.Equals(default(SGVisionRtn)))
            {
                cvRst = new SGVisionRtn(true);
                cvRst.ErrorMsg = result.ErrorMessage;
                return ToLegacyCode(result.Status);
            }

            cvRst = result.Response;
            return GVisionRtnCode.OK;
        }

        public GVisionRtnCode RunAndWaitRst(string tabName, int portOrCam, out string cvRstStr,
            params Tuple<string, string>[] prms)
        {
            ShareMemBaseMgr.Ins.ShareMem.CheckStartListenImage();
            RpcCallResult<JToken> result = Execute<RunScriptRequest, JToken>(
                "RunScript", portOrCam, CreateRunScriptRequest(tabName, prms), (int)TimeoutMs);
            if (!result.TransportSucceeded)
            {
                cvRstStr = string.Empty;
                return ToLegacyCode(result.Status);
            }

            cvRstStr = result.Response == null
                ? string.Empty
                : result.Response.ToString(Formatting.None);
            return GVisionRtnCode.OK;
        }

        public GVisionRtnCode RunAndWaitRst(string tabName, string camAlias, out SGVisionRtn cvRst,
            params Tuple<string, string>[] prms)
        {
            if (camAliasIdDic.ContainsKey(camAlias))
            {
                return RunAndWaitRst(tabName, camAliasIdDic[camAlias], out cvRst, prms);
            }

            cvRst = new SGVisionRtn(true);
            return GVisionRtnCode.NoDefine;
        }

        public GVisionRtnCode RunAndWaitRst(string tabName, string camAlias, out string cvRstStr,
            params Tuple<string, string>[] prms)
        {
            if (camAliasIdDic.ContainsKey(camAlias))
            {
                return RunAndWaitRst(tabName, camAliasIdDic[camAlias], out cvRstStr, prms);
            }

            cvRstStr = string.Empty;
            return GVisionRtnCode.NoDefine;
        }

        public GVisionRtnCode RunNoWait(string tabName, int portOrCam, params Tuple<string, string>[] prms)
        {
            var pending = new PendingLegacyCall();
            lock (pendingLegacyLock)
            {
                if (pendingLegacyCalls.ContainsKey(portOrCam))
                {
                    return GVisionRtnCode.FuncRtnTimeout;
                }
                pendingLegacyCalls[portOrCam] = pending;
            }

            RunScriptRequest request = CreateRunScriptRequest(tabName, prms);
            ThreadPool.QueueUserWorkItem(_ =>
            {
                RpcCallResult<JToken> result = Execute<RunScriptRequest, JToken>(
                    "RunScript", portOrCam, request, (int)TimeoutMs);
                pending.Code = result.TransportSucceeded ? GVisionRtnCode.OK : ToLegacyCode(result.Status);
                pending.ResultText = result.Response == null
                    ? result.ErrorMessage
                    : result.Response.ToString(Formatting.None);
                pending.Completed.Set();
            });
            return GVisionRtnCode.OK;
        }

        public GVisionRtnCode WaitRst(int portOrCam, out SGVisionRtn cvRst, uint waitTime)
        {
            string resultText;
            GVisionRtnCode ret = WaitRst(portOrCam, out resultText, waitTime);
            if (ret != GVisionRtnCode.OK)
            {
                cvRst = new SGVisionRtn(true);
                return ret;
            }

            if (string.IsNullOrWhiteSpace(resultText))
            {
                cvRst = new SGVisionRtn(true);
                return GVisionRtnCode.DataLose;
            }

            try
            {
                cvRst = JsonConvert.DeserializeObject<SGVisionRtn>(resultText);
            }
            catch
            {
                cvRst = new SGVisionRtn(true);
                cvRst.ErrorMsg = resultText;
                cvRst.StringDic["Error"] = resultText;
            }

            return ret;
        }

        public GVisionRtnCode WaitRst(int portOrCam, out string cvRstStr, uint waitTime)
        {
            cvRstStr = string.Empty;
            PendingLegacyCall pending;
            lock (pendingLegacyLock)
            {
                if (!pendingLegacyCalls.TryGetValue(portOrCam, out pending))
                {
                    return GVisionRtnCode.NoDefine;
                }
            }

            if (!pending.Completed.WaitOne((int)waitTime))
            {
                return GVisionRtnCode.TimeOut;
            }

            lock (pendingLegacyLock)
            {
                pendingLegacyCalls.Remove(portOrCam);
            }
            cvRstStr = pending.ResultText ?? string.Empty;
            pending.Completed.Dispose();
            return pending.Code;
        }

        public GVisionRtnCode SendOrder(string order, out string rtn, uint timeoutMs = 2000, int spanTime = 0, int port = -1)
        {
            rtn = string.Empty;
            if (spanTime > 0)
            {
                Thread.Sleep(spanTime);
            }

            RpcCallResult<JToken> result = Execute<LegacyCommandRequest, JToken>(
                "LegacyCommand", port, new LegacyCommandRequest { Command = order }, (int)timeoutMs);
            if (!result.TransportSucceeded)
            {
                return ToLegacyCode(result.Status);
            }

            rtn = result.Response == null ? string.Empty :
                result.Response.Type == JTokenType.String
                    ? result.Response.Value<string>()
                    : result.Response.ToString(Formatting.None);
            return GVisionRtnCode.OK;
        }

        private static RunScriptRequest CreateRunScriptRequest(
            string tabName,
            IEnumerable<Tuple<string, string>> parameters)
        {
            var request = new RunScriptRequest { TabName = tabName ?? string.Empty };
            foreach (Tuple<string, string> parameter in parameters ?? Enumerable.Empty<Tuple<string, string>>())
            {
                request.Parameters[parameter.Item1] = parameter.Item2;
            }
            return request;
        }

        private static GVisionRtnCode ToLegacyCode(RpcTransportStatus status)
        {
            switch (status)
            {
                case RpcTransportStatus.VersionMismatch:
                    return GVisionRtnCode.VersionErr;
                case RpcTransportStatus.Unavailable:
                    return GVisionRtnCode.NoFindGVision;
                case RpcTransportStatus.Busy:
                    return GVisionRtnCode.FuncRtnTimeout;
                case RpcTransportStatus.InvalidData:
                case RpcTransportStatus.PayloadTooLarge:
                    return GVisionRtnCode.DataLose;
                default:
                    return GVisionRtnCode.TimeOut;
            }
        }

        public GVisionRtnCode GetGVisionInfo(out IList<STabInfo> infos)
        {
            infos = new List<STabInfo>();
            string jsonText;
            GVisionRtnCode ret = SendOrder("GetAllTabs", out jsonText, 1200, 50);
            if (ret != GVisionRtnCode.OK || string.IsNullOrWhiteSpace(jsonText))
            {
                return ret;
            }

            if (string.IsNullOrWhiteSpace(ShareMemBaseMgr.Ins.GVisinoEXEPath) &&
                !string.IsNullOrWhiteSpace(ShareMemBaseMgr.Ins.ShareMem.EXEPath))
            {
                ShareMemBaseMgr.Ins.GVisinoEXEPath = ShareMemBaseMgr.Ins.ShareMem.EXEPath;
            }

            try
            {
                infos = JsonConvert.DeserializeObject<List<STabInfo>>(jsonText);
            }
            catch
            {
                return GVisionRtnCode.NoDefine;
            }

            return GVisionRtnCode.OK;
        }
    }
}
