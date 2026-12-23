using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.Runtime.InteropServices;
using Griffins.ImeIOT.Generic.Vision;
using System.Drawing.Imaging;
namespace GKG.Vision
{
    /// <summary>
    /// 面向前端（界面层）的视觉服务
    /// 将 GVisionQt 位图事件转换为 byte[] 事件，供 UI/Web 层使用
    /// </summary>
    public sealed class FrontendVisionService : IFrontendVisionService
    {
        /// <summary>模拟抓图上送线程运行开关</summary>
        private volatile bool _running;

        /// <summary>模拟抓图上送线程</summary>
        private Thread? _grabThread;

        /// <summary>本地模拟图片池：后台预载（解码+缩放为 BMP），发送时随机取一张；池为空（未加载好或无图）时不发送</summary>
        private byte[][] _imagePool = Array.Empty<byte[]>();

        /// <summary>
        /// 初始化前端视觉服务：后台预加载本地模拟图片池，并启动后台线程持续上送抓图结果。
        /// </summary>
        public FrontendVisionService()
        {
            // 后台预载图片池，避免启动时解码大图卡住界面；读完后整体替换，期间池为空则不上送图像
            Task.Run(() => Interlocked.Exchange(ref _imagePool, LoadImagePool()));
            _running = true;
            _grabThread = new Thread(() =>
            {
                while (_running)
                {
                    // 每帧从图片池随机取一张；池为空（未加载完成或没图片）时不显示图像
                    var pool = _imagePool;
                    if (pool.Length > 0)
                        NotifyGrabImageSucceeded(pool[Random.Shared.Next(pool.Length)]);
                    Thread.Sleep(100);
                }
            })
            {
                IsBackground = true, // 设置为后台线程
            };
            _grabThread.Start();
        }

        public event EventHandler<GrabImageSucceededEventArgs>? GrabImageSucceeded;

        /// <summary>
        /// 通知前端抓图成功。
        /// </summary>
        /// <param name="imageBytes">图像字节数据。</param>
        public void NotifyGrabImageSucceeded(byte[] imageBytes)
        {
            GrabImageSucceeded?.Invoke(this, new GrabImageSucceededEventArgs(imageBytes));
        }

        /// <summary>
        /// 预加载模拟抓图图片池：读取程序 exe 同目录下 Images 文件夹中的全部图片，
        /// 统一解码并等比缩放为 BMP 字节缓存（便于非开发人员随加随换图片）。
        /// 没有图片或全部损坏时返回空池，发送循环将不显示图像。
        /// </summary>
        /// <returns>图片字节数组池（BMP 格式），可能为空。</returns>
        private static byte[][] LoadImagePool()
        {
            // 读取 exe 旁 Images 目录下所有图片；支持 jpg/jpeg/png/bmp 等常见格式
            var imagesDir = Path.Combine(AppContext.BaseDirectory, "Images");
            if (Directory.Exists(imagesDir))
            {
                var files = Directory.GetFiles(imagesDir, "*.jpg")
                    .Concat(Directory.GetFiles(imagesDir, "*.jpeg"))
                    .Concat(Directory.GetFiles(imagesDir, "*.png"))
                    .Concat(Directory.GetFiles(imagesDir, "*.bmp"))
                    .ToArray();
                if (files.Length > 0)
                {
                    var pool = new List<byte[]>(files.Length);
                    foreach (var file in files)
                    {
                        try
                        {
                            using var bitmap = ImageConvertHelper.BytesToBitmap(File.ReadAllBytes(file));
                            pool.Add(ScaleToBmpBytes(bitmap));
                        }
                        catch
                        {
                            // 单张图片损坏时跳过，不影响其余图片
                        }
                    }
                    return pool.ToArray();
                }
            }

            // 没有找到图片：返回空池，不显示图像
            return Array.Empty<byte[]>();
        }

        /// <summary>
        /// 等比缩放至目标框内（默认 1280x800，保留原图宽高比，小图不放大）并编码为 BMP 字节，
        /// 便于与"不缩放"模式对比性能。
        /// </summary>
        private static byte[] ScaleToBmpBytes(System.Drawing.Bitmap source, int maxWidth = 810, int maxHeight = 500)
        {
            // 等比缩放：长宽比不变，缩到能放进 maxWidth x maxHeight 的框内，小图不放大
            double scale = Math.Min(1.0, Math.Min(maxWidth / (double)source.Width, maxHeight / (double)source.Height));
            int width = Math.Max(1, (int)Math.Round(source.Width * scale));
            int height = Math.Max(1, (int)Math.Round(source.Height * scale));
            using var scaled = (width == source.Width && height == source.Height)
                ? (System.Drawing.Bitmap)source.Clone()
                : new System.Drawing.Bitmap(source, width, height);
            return ImageConvertHelper.BitmapToBytes(scaled, System.Drawing.Imaging.ImageFormat.Bmp);
        }

        /// <summary>
        /// 取消订阅并释放实时客户端。
        /// </summary>
        private void DisposeRealtimeStream()
        {
           
        }
        /// <summary>
        /// 释放实时图像相关资源：停止模拟上送线程。
        /// </summary>
        public void Dispose()
        {
            _running = false;
            _grabThread?.Join(500);   //阻塞等待线程退出
            DisposeRealtimeStream();
        }
    }
}