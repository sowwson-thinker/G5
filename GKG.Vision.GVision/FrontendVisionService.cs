using Griffins.ImeIOT.Generic.Vision;
using ShareMemRPCLite;

namespace GKG.Vision
{
    /// <summary>
    /// 只转发已建立业务会话的相机帧，不预订阅固定相机范围。
    /// </summary>
    public sealed class FrontendVisionService : IFrontendVisionService
    {
        private readonly GVisionConnectionHub hub;
        private readonly bool ownsHub;
        private readonly HashSet<int> activeCameraIds = new();
        private readonly object syncRoot = new();
        private bool disposed;

        public FrontendVisionService()
            : this(new GVisionConnectionHub(), true)
        {
        }

        internal FrontendVisionService(GVisionConnectionHub hub, bool ownsHub = false)
        {
            this.hub = hub ?? throw new ArgumentNullException(nameof(hub));
            this.ownsHub = ownsHub;
            hub.CameraSessionOpened += OnCameraSessionOpened;
            hub.CameraSessionClosed += OnCameraSessionClosed;
            hub.FrameReceived += OnFrameReceived;
            lock (syncRoot) activeCameraIds.UnionWith(hub.OpenCameraIds);
        }

        public event EventHandler<GrabImageSucceededEventArgs>? GrabImageSucceeded;

        public void NotifyGrabImageSucceeded(byte[] imageBytes)
        {
            ArgumentNullException.ThrowIfNull(imageBytes);
            GrabImageSucceeded?.Invoke(this, new GrabImageSucceededEventArgs(imageBytes));
        }

        private void OnCameraSessionOpened(object? sender, int cameraId)
        {
            lock (syncRoot) activeCameraIds.Add(cameraId);
        }

        private void OnCameraSessionClosed(object? sender, int cameraId)
        {
            lock (syncRoot) activeCameraIds.Remove(cameraId);
        }

        private void OnFrameReceived(object? sender, SharedImageFrameEventArgs e)
        {
            SharedImageFrame? frame = e?.Frame;
            if (frame == null) return;
            lock (syncRoot)
            {
                if (!activeCameraIds.Contains(frame.CameraId)) return;
            }

            try
            {
                byte[] imageBytes = VisionBmpEncoder.Encode(frame);
                GrabImageSucceeded?.Invoke(this,
                    new GrabImageSucceededEventArgs(imageBytes, frame.CameraId));
            }
            catch (Exception exception)
            {
                Console.WriteLine($"编码 CameraID={frame.CameraId} 的预览帧失败：{exception.Message}");
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            hub.CameraSessionOpened -= OnCameraSessionOpened;
            hub.CameraSessionClosed -= OnCameraSessionClosed;
            hub.FrameReceived -= OnFrameReceived;
            lock (syncRoot) activeCameraIds.Clear();
            if (ownsHub) hub.Dispose();
        }
    }
}
