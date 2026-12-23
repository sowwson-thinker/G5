using System.IO.MemoryMappedFiles;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using ShareMemRPCLite;

// 使用独立匿名映射，不连接生产 CameraShow、不发送采图命令。
foreach (SharedPixelFormat format in new[] { SharedPixelFormat.Mono8, SharedPixelFormat.Bgr24 })
{
    using var mapping = MemoryMappedFile.CreateNew(null, 576);
    using var view = mapping.CreateViewAccessor();
    int stride = format == SharedPixelFormat.Mono8 ? 3 : 9;
    view.Write(0, RpcProtocol.ImageMagic);
    view.Write(4, (ushort)2); view.Write(6, (ushort)64); view.Write(8, (ushort)128); view.Write(10, (ushort)2);
    view.Write(12, 128); view.Write(16, 0); view.Write(24, 7L);
    view.Write(64, 7L);
    string imageId = Guid.NewGuid().ToString("N");
    string requestId = Guid.NewGuid().ToString("N");
    view.WriteArray(72, Encoding.ASCII.GetBytes(imageId), 0, 32);
    view.WriteArray(104, Encoding.ASCII.GetBytes(requestId), 0, 32);
    view.Write(144, 2); view.Write(148, 3); view.Write(152, 1); view.Write(156, stride);
    view.Write(160, (int)format); view.Write(164, stride); view.Write(168, (int)SharedImageFlags.Result);
    var pixels = Enumerable.Range(0, stride).Select(v => (byte)(v * 23)).ToArray();
    view.WriteArray(192, pixels, 0, pixels.Length);
    var assembly = typeof(CallGVision).Assembly;
    var shareType = assembly.GetType("ShareMemRPCLite.SOneCamShareMem", true)!;
    var share = RuntimeHelpers.GetUninitializedObject(shareType);
    shareType.GetProperty("ImageAccessor")!.SetValue(share, view);
    var read = assembly.GetType("ShareMemRPCLite.UnitShareMem", true)!.GetMethod("TryReadImageFrame", BindingFlags.NonPublic | BindingFlags.Static)!;
    object?[] readArgs = { share, null, null, null };
    if (!(bool)read.Invoke(null, readArgs)! || view.ReadInt64(172) != 0)
        throw new Exception("预览读取不应确认消费结果帧。");
    readArgs = new object?[] { share, imageId, null, null };
    if (!(bool)read.Invoke(null, readArgs)! || readArgs[2] is not SharedImageFrame frame
        || frame.CameraId != 2 || frame.RequestId != requestId || frame.ImageId != imageId
        || !frame.Pixels.SequenceEqual(pixels) || view.ReadInt64(172) != 7)
        throw new Exception("精确读取/消费确认/像素一致性失败。");
    view.Write(64, -1L);
    if ((bool)read.Invoke(null, readArgs)!) throw new Exception("写入中的槽不允许交付。");
}
Console.WriteLine("共享内存回归通过：Mono8/Bgr24 奇数宽度、元数据/字节一致、预览不确认、业务精确消费、写入槽拒读。");
