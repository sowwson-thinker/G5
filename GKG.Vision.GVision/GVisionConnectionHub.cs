using ShareMemRPCLite;

namespace GKG.Vision;

internal interface IGVisionRpcClient : IDisposable
{
    RpcCallResult<TResponse> Execute<TRequest, TResponse>(string operation, int cameraPort, TRequest request, int timeoutMs);
    SharedImageFrame ReadImageById(int cameraId, string imageId);
    bool SetReceiveBitmapCamIndex(int cameraId, bool enabled);
    event EventHandler<SharedImageFrameEventArgs> FrameReceived;
}

internal sealed class GVisionRpcClient : IGVisionRpcClient
{
    internal CallGVision Call { get; }
    public GVisionRpcClient(CallGVision call) => Call = call ?? throw new ArgumentNullException(nameof(call));
    public event EventHandler<SharedImageFrameEventArgs> FrameReceived
    {
        add => Call.FrameReceived += value;
        remove => Call.FrameReceived -= value;
    }
    public RpcCallResult<TResponse> Execute<TRequest, TResponse>(string operation, int cameraPort, TRequest request, int timeoutMs) =>
        Call.Execute<TRequest, TResponse>(operation, cameraPort, request, timeoutMs);
    public SharedImageFrame ReadImageById(int cameraId, string imageId) => Call.ReadImageById(cameraId, imageId);
    public bool SetReceiveBitmapCamIndex(int cameraId, bool enabled) => Call.SetReceiveBitmapCamIndex(cameraId, enabled);
    public void Dispose() => Call.Dispose();
}

internal sealed class GVisionConnectionHub : IDisposable
{
    private readonly IGVisionRpcClient rpc;
    private readonly object syncRoot = new();
    private readonly Dictionary<string, SessionReference> sessions = new(StringComparer.OrdinalIgnoreCase);
    private string serverInstanceId = string.Empty;
    private bool disposed;
    internal CallGVision? LegacyCall => (rpc as GVisionRpcClient)?.Call;
    private sealed class SessionReference
    {
        public OpenCameraByUserResult Session { get; set; } = new();
        public string Owner { get; set; } = string.Empty;
    }
    public GVisionConnectionHub() : this(new GVisionRpcClient(new CallGVision())) { }
    public GVisionConnectionHub(IGVisionRpcClient rpc)
    {
        this.rpc = rpc ?? throw new ArgumentNullException(nameof(rpc));
        rpc.FrameReceived += OnFrameReceived;
    }
    public event EventHandler<SharedImageFrameEventArgs>? FrameReceived;
    public event EventHandler<int>? CameraSessionOpened;
    public event EventHandler<int>? CameraSessionClosed;
    public int[] OpenCameraIds
    {
        get { lock (syncRoot) return sessions.Values.Select(s => s.Session.CameraID).Distinct().ToArray(); }
    }
    public OpenCameraByUserResult? FindSession(string id)
    {
        lock (syncRoot) return sessions.TryGetValue(id, out var entry) ? entry.Session : null;
    }
    public RpcCallResult<TResponse> Execute<TRequest, TResponse>(string operation, int cameraPort, TRequest request, int timeoutMs)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var result = rpc.Execute<TRequest, TResponse>(operation, cameraPort, request, timeoutMs);
        if (result.Response is VisionResponseBase response && response.ErrorCode == VisionErrorCodes.InvalidSession)
            ClearSessionsForServerRestart();
        return result;
    }
    public OpenCameraByUserResult Open(OpenCameraByUserParams parameters, string owner)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        parameters.RequestId = NormalizeRequestId(parameters.RequestId);
        // Open/Close 串行修改引用，不锁住其他相机的检测调用。
        lock (syncRoot)
        {
            SessionReference? existing = sessions.Values.FirstOrDefault(entry =>
                string.Equals(entry.Session.UserName?.Trim(), parameters.UserName?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                if (existing.Owner == owner)
                {
                    existing.Session.RequestId = parameters.RequestId;
                    return existing.Session;
                }
                return new OpenCameraByUserResult
                {
                    RequestId = parameters.RequestId,
                    ErrorCode = VisionErrorCodes.CameraBusy,
                    ErrorMessage = "该用户的相机会话已由另一个视觉 Driver 持有。"
                };
            }
            var result = Unwrap(rpc.Execute<OpenCameraByUserParams, OpenCameraByUserResult>(
                VisionCmdIDs.OpenCameraByUser, -1, parameters, Math.Max(1, parameters.TimeoutMs)), parameters.RequestId, new OpenCameraByUserResult());
            if (!string.IsNullOrEmpty(result.ServerInstanceId) && result.ServerInstanceId != serverInstanceId)
            {
                ClearSessionsForServerRestart();
                serverInstanceId = result.ServerInstanceId;
            }
            if (!result.IsOk || string.IsNullOrWhiteSpace(result.SessionId)) return result;
            if (!sessions.TryGetValue(result.SessionId, out var entry))
            {
                entry = new SessionReference();
                sessions[result.SessionId] = entry;
                rpc.SetReceiveBitmapCamIndex(result.CameraID, true);
                CameraSessionOpened?.Invoke(this, result.CameraID);
            }
            entry.Session = result;
            entry.Owner = owner;
            return result;
        }
    }
    public CloseCameraSessionResult Close(string sessionId, string requestId, int timeoutMs = 1000, string owner = "")
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        lock (syncRoot)
        {
            if (!sessions.TryGetValue(sessionId, out var entry) || entry.Owner != owner)
                return new CloseCameraSessionResult { RequestId = NormalizeRequestId(requestId), SessionId = sessionId,
                    ErrorCode = VisionErrorCodes.InvalidSession, ErrorMessage = "SessionId 无效或不属于当前 Driver。" };
            var parameters = new CloseCameraSessionParams { RequestId = NormalizeRequestId(requestId), SessionId = sessionId, TimeoutMs = timeoutMs };
            var result = Unwrap(rpc.Execute<CloseCameraSessionParams, CloseCameraSessionResult>(VisionCmdIDs.CloseCameraSession,
                entry.Session.CameraID, parameters, timeoutMs), parameters.RequestId, new CloseCameraSessionResult());
            // 远端拒绝关闭时保留本地状态，允许调用方稍后再次关闭。
            if (result.IsOk || result.ErrorCode == VisionErrorCodes.InvalidSession)
            {
                sessions.Remove(sessionId);
                rpc.SetReceiveBitmapCamIndex(entry.Session.CameraID, false);
                CameraSessionClosed?.Invoke(this, entry.Session.CameraID);
            }
            return result;
        }
    }
    public SharedImageFrame ReadImageById(int cameraId, string imageId)
    {
        lock (syncRoot)
        {
            var frame = rpc.ReadImageById(cameraId, imageId);
            if (frame.CameraId != cameraId || frame.ImageId != imageId)
                throw new InvalidOperationException("结果帧的 CameraID/ImageId 不匹配。");
            return frame;
        }
    }
    public void ClearSessionsForServerRestart()
    {
        lock (syncRoot)
        {
            var cameras = OpenCameraIds;
            sessions.Clear();
            foreach (int camera in cameras)
            {
                rpc.SetReceiveBitmapCamIndex(camera, false);
                CameraSessionClosed?.Invoke(this, camera);
            }
        }
    }
    public void Dispose()
    {
        if (disposed) return;
        ClearSessionsForServerRestart();
        disposed = true;
        rpc.FrameReceived -= OnFrameReceived;
        rpc.Dispose();
    }
    public static string NormalizeRequestId(string? requestId) =>
        Guid.TryParse(requestId, out Guid parsed) ? parsed.ToString("N") : Guid.NewGuid().ToString("N");
    public static TResponse Unwrap<TResponse>(RpcCallResult<TResponse> callResult, string requestId, TResponse fallback) where TResponse : VisionResponseBase
    {
        if (callResult.TransportSucceeded && callResult.Response != null) return callResult.Response;
        fallback.IsOk = false;
        fallback.RequestId = requestId;
        fallback.ErrorCode = string.IsNullOrWhiteSpace(callResult.ErrorCode) ? VisionErrorCodes.RpcUnavailable : callResult.ErrorCode;
        fallback.ErrorMessage = callResult.ErrorMessage;
        fallback.ElapsedMs = callResult.ElapsedMs;
        return fallback;
    }
    private void OnFrameReceived(object? sender, SharedImageFrameEventArgs e) => FrameReceived?.Invoke(this, e);
}
