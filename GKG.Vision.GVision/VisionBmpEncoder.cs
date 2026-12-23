using ShareMemRPCLite;

namespace GKG.Vision
{
    public static class VisionBmpEncoder
    {
        public static byte[] Encode(SharedImageFrame frame)
        {
            ArgumentNullException.ThrowIfNull(frame);
            ArgumentNullException.ThrowIfNull(frame.Pixels);
            int bytesPerPixel = frame.PixelFormat switch
            {
                SharedPixelFormat.Mono8 => 1,
                SharedPixelFormat.Bgr24 => 3,
                _ => throw new NotSupportedException($"不支持的像素格式：{frame.PixelFormat}"),
            };
            if (frame.Stride != frame.Width * bytesPerPixel || frame.Pixels.Length != frame.Stride * frame.Height)
            {
                throw new InvalidDataException("图像 Stride 或像素长度不符合协议。 ");
            }

            int paletteSize = bytesPerPixel == 1 ? 256 * 4 : 0;
            int rowSize = (frame.Stride + 3) & ~3;
            int pixelOffset = 14 + 40 + paletteSize;
            int fileSize = checked(pixelOffset + rowSize * frame.Height);
            byte[] bmp = new byte[fileSize];
            using var stream = new MemoryStream(bmp, writable: true);
            using var writer = new BinaryWriter(stream);
            writer.Write((byte)'B'); writer.Write((byte)'M');
            writer.Write(fileSize); writer.Write(0); writer.Write(pixelOffset);
            writer.Write(40); writer.Write(frame.Width); writer.Write(frame.Height);
            writer.Write((short)1); writer.Write((short)(bytesPerPixel * 8));
            writer.Write(0); writer.Write(rowSize * frame.Height);
            writer.Write(3780); writer.Write(3780);
            writer.Write(bytesPerPixel == 1 ? 256 : 0); writer.Write(0);
            if (bytesPerPixel == 1)
            {
                for (int value = 0; value < 256; value++)
                {
                    writer.Write((byte)value); writer.Write((byte)value); writer.Write((byte)value); writer.Write((byte)0);
                }
            }

            byte[] padding = new byte[rowSize - frame.Stride];
            for (int row = frame.Height - 1; row >= 0; row--)
            {
                writer.Write(frame.Pixels, row * frame.Stride, frame.Stride);
                writer.Write(padding);
            }
            return bmp;
        }
    }
}
