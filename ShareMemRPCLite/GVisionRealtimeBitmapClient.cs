using System;
using System.Collections.Generic;
using System.Threading;

namespace ShareMemRPCLite
{
    public sealed class RealtimeClientErrorEventArgs : EventArgs
    {
        public string Message { get; private set; }

        public Exception Exception { get; private set; }

        public RealtimeClientErrorEventArgs(string message, Exception exception)
        {
            Message = message ?? string.Empty;
            Exception = exception;
        }
    }

    /// <summary>
    /// Wraps CallGVision image subscription lifecycle for a single camera.
    /// Handles invoke/re-subscribe/re-listen automatically on a timer.
    /// </summary>
    public sealed class GVisionRealtimeBitmapClient : IDisposable
    {
        private readonly object syncRoot = new object();
        private readonly CallGVision gVision;
        private readonly int camId;
        private readonly int ensureIntervalMs;
        private readonly bool subscribeAllCams;
        private readonly int subscribeMaxCamId;
        private readonly Timer ensureTimer;
        private readonly HashSet<int> subscribedCamIds = new HashSet<int>();
        private readonly HashSet<int> pendingInitialFrameCamIds = new HashSet<int>();
        private EventHandler<ReceiveBitmapEventArgs> bitmapReceived;
        private int ensureRunning;
        private bool started;
        private bool disposed;

        public GVisionRealtimeBitmapClient(
            int camId = 0,
            bool isInvokeGVision = true,
            int ensureIntervalMs = 2000,
            bool subscribeAllCams = false,
            int subscribeMaxCamId = 15)
        {
            this.camId = camId;
            this.ensureIntervalMs = Math.Max(200, ensureIntervalMs);
            this.subscribeAllCams = subscribeAllCams;
            this.subscribeMaxCamId = Math.Max(0, subscribeMaxCamId);
            gVision = new CallGVision(isInvokeGVision);
            gVision.WhenInvokeGVision += GVision_WhenInvokeGVision;
            gVision.FrameReceived += GVision_FrameReceived;
            ensureTimer = new Timer(EnsureTimerTick, null, Timeout.Infinite, Timeout.Infinite);
        }

        public int CamId
        {
            get { return camId; }
        }

        public ProtocolInfo ProtocolInfo
        {
            get { return gVision.ProtocolInfo; }
        }

        /// <summary>
        /// 接收保持原始像素格式的 V2 图像帧。Mono8 不会在此链路中转换为三通道。
        /// </summary>
        public event EventHandler<SharedImageFrameEventArgs> FrameReceived;

        /// <summary>
        /// 兼容旧 UI 的 System.Drawing 位图事件；仅存在订阅者时才执行位图转换。
        /// </summary>
        public event EventHandler<ReceiveBitmapEventArgs> BitmapReceived
        {
            add
            {
                lock (syncRoot)
                {
                    bool attach = bitmapReceived == null;
                    bitmapReceived += value;
                    if (attach)
                    {
                        gVision.WhenReceiveBitmap += GVision_WhenReceiveBitmap;
                    }
                }
            }
            remove
            {
                lock (syncRoot)
                {
                    bitmapReceived -= value;
                    if (bitmapReceived == null)
                    {
                        gVision.WhenReceiveBitmap -= GVision_WhenReceiveBitmap;
                    }
                }
            }
        }

        public event EventHandler<RealtimeClientErrorEventArgs> Error;

        public void Start()
        {
            ThrowIfDisposed();

            lock (syncRoot)
            {
                if (started)
                {
                    return;
                }

                started = true;
            }

            ensureTimer.Change(0, ensureIntervalMs);
            ScheduleEnsure();
        }

        public void Stop()
        {
            lock (syncRoot)
            {
                if (!started)
                {
                    return;
                }

                started = false;
            }

            ensureTimer.Change(Timeout.Infinite, Timeout.Infinite);

            try
            {
                if (subscribeAllCams)
                {
                    List<int> camIdsToUnsubscribe;
                    lock (syncRoot)
                    {
                        camIdsToUnsubscribe = new List<int>(subscribedCamIds);
                    }

                    foreach (int subscribedCamId in camIdsToUnsubscribe)
                    {
                        gVision.SetReceiveBitmapCamIndex(subscribedCamId, false);
                    }
                }
                else
                {
                    gVision.SetReceiveBitmapCamIndex(camId, false);
                }
            }
            catch (Exception ex)
            {
                OnError(string.Format("Realtime unsubscribe failed: {0}", ex.Message), ex);
            }
            finally
            {
                lock (syncRoot)
                {
                    if (subscribeAllCams)
                    {
                        subscribedCamIds.Clear();
                    }
                    else
                    {
                        subscribedCamIds.Remove(camId);
                    }
                    pendingInitialFrameCamIds.Clear();
                }
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            Stop();

            gVision.WhenInvokeGVision -= GVision_WhenInvokeGVision;
            gVision.FrameReceived -= GVision_FrameReceived;
            lock (syncRoot)
            {
                if (bitmapReceived != null)
                {
                    gVision.WhenReceiveBitmap -= GVision_WhenReceiveBitmap;
                    bitmapReceived = null;
                }
            }

            ensureTimer.Dispose();
            gVision.Dispose();
        }

        private void EnsureTimerTick(object state)
        {
            ScheduleEnsure();
        }

        private void GVision_WhenInvokeGVision(object sender, EventArgs e)
        {
            lock (syncRoot)
            {
                foreach (int subscribedCamId in subscribedCamIds)
                {
                    pendingInitialFrameCamIds.Add(subscribedCamId);
                }
            }
            ScheduleEnsure();
        }

        private void ScheduleEnsure()
        {
            if (disposed || !started)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref ensureRunning, 1, 0) != 0)
            {
                return;
            }

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    EnsureSubscription();
                }
                finally
                {
                    Interlocked.Exchange(ref ensureRunning, 0);
                }
            });
        }

        private void EnsureSubscription()
        {
            if (disposed || !started)
            {
                return;
            }

            try
            {
                gVision.CheckAndInvokeGVision();
                if (disposed || !started)
                {
                    return;
                }

                EnsureCameraSubscriptions();
                if (disposed || !started)
                {
                    return;
                }

                try
                {
                    gVision.CheckStartListenImage();
                    RequestPendingInitialFrames();
                }
                catch (Exception ex)
                {
                    OnError(string.Format("Refresh Cam{0} failed: {1}", camId, ex.Message), ex);
                }
            }
            catch (Exception ex)
            {
                OnError(string.Format("Ensure realtime stream failed: {0}", ex.Message), ex);
            }
        }

        private void EnsureCameraSubscriptions()
        {
            if (subscribeAllCams)
            {
                for (int id = 0; id <= subscribeMaxCamId; id++)
                {
                    EnsureSingleCamSubscription(id);
                }
                return;
            }

            EnsureSingleCamSubscription(camId);
        }

        private void EnsureSingleCamSubscription(int targetCamId)
        {
            Exception subscribeError = null;

            lock (syncRoot)
            {
                if (disposed || !started)
                {
                    return;
                }

                if (subscribedCamIds.Contains(targetCamId))
                {
                    return;
                }

                try
                {
                    if (gVision.SetReceiveBitmapCamIndex(targetCamId, true))
                    {
                        subscribedCamIds.Add(targetCamId);
                        pendingInitialFrameCamIds.Add(targetCamId);
                    }
                }
                catch (Exception ex)
                {
                    subscribeError = ex;
                }
            }

            if (subscribeError != null)
            {
                OnError(string.Format("Subscribe Cam{0} failed: {1}", targetCamId, subscribeError.Message), subscribeError);
            }
        }

        private void RequestPendingInitialFrames()
        {
            List<int> pendingCamIds;
            lock (syncRoot)
            {
                pendingCamIds = new List<int>(pendingInitialFrameCamIds);
                pendingInitialFrameCamIds.Clear();
            }

            foreach (int pendingCamId in pendingCamIds)
            {
                gVision.ReceiveShowImageOnce(pendingCamId);
            }
        }

        private void GVision_WhenReceiveBitmap(object sender, ReceiveBitmapEventArgs e)
        {
            if (e == null || e.Image == null)
            {
                return;
            }

            if (!subscribeAllCams && e.CamID != camId)
            {
                e.Image.Dispose();
                return;
            }

            EventHandler<ReceiveBitmapEventArgs> handler;
            lock (syncRoot)
            {
                handler = bitmapReceived;
            }
            if (handler != null)
            {
                handler(this, e);
                return;
            }

            e.Image.Dispose();
        }

        private void GVision_FrameReceived(object sender, SharedImageFrameEventArgs e)
        {
            if (e == null || e.Frame == null)
            {
                return;
            }

            if (!subscribeAllCams && e.Frame.CameraId != camId)
            {
                return;
            }

            EventHandler<SharedImageFrameEventArgs> handler = FrameReceived;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private void OnError(string message, Exception ex)
        {
            EventHandler<RealtimeClientErrorEventArgs> handler = Error;
            if (handler != null)
            {
                handler(this, new RealtimeClientErrorEventArgs(message, ex));
            }
        }

        private void ThrowIfDisposed()
        {
            if (disposed)
            {
                throw new ObjectDisposedException("GVisionRealtimeBitmapClient");
            }
        }
    }
}
