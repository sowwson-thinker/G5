using GF_Gereric;
using System;

namespace GKG.Robot
{
    /// <summary>
    /// RFID 读头专用参数：在通用串口参数基础上增加读头设备地址和固定标签读写区域。
    /// 字段保持平铺结构，兼容原 SygoleRFIDReaderFactoryParams 的序列化数据。
    /// </summary>
    public class RFIDReaderParameters : SerialPortParameters
    {
        /// <summary>
        /// 读头在通信总线上的设备地址，用于选中读头，不是标签内的存储地址
        /// </summary>
        public byte DeviceAddress { get; set; } = 2;

        /// <summary>
        /// 固定读写区域在标签内的起始字节偏移，0 表示第一个字节，当前要求为非负偶数
        /// </summary>
        public int StartOffsetBytes { get; set; } = 0;

        /// <summary>
        /// 从起始偏移开始读写的字节数，当前要求为正偶数；写入数据的字节数必须与此长度完全相同
        /// </summary>
        public int RegionLengthBytes { get; set; } = 96;

        /// <summary>
        /// 校验完整串口参数、设备地址相关的标签区域配置及寄存器地址范围。
        /// </summary>
        /// <exception cref="ArgumentException">串口或标签区域配置不合法时抛出。</exception>
        public override void Validate()
        {
            base.Validate();

            if (StartOffsetBytes < 0 || RegionLengthBytes <= 0 ||
                StartOffsetBytes % 2 != 0 || RegionLengthBytes % 2 != 0)
            {
                throw new ArgumentException("RFID 标签起始字节偏移必须为非负偶数，区域字节数必须为正偶数。");
            }

            if ((long)StartOffsetBytes + RegionLengthBytes > ((long)ushort.MaxValue + 1) * 2)
            {
                throw new ArgumentException("RFID 读写区域超出标签寄存器地址范围。");
            }
        }

        /// <summary>
        /// 按当前固定区域生成 RFID 读取指令参数，调用方无需处理寄存器地址和数量的换算。
        /// </summary>
        /// <returns>绑定当前设备地址和固定区域的读取指令参数</returns>
        public ReadRFID_Param CreateReadParam()
        {
            Validate();
            return new ReadRFID_Param
            {
                DeviceAddress = DeviceAddress,
                StartRegisterAddress = (ushort)(StartOffsetBytes / 2),
                RegisterCount = RegionLengthBytes / 2
            };
        }

        /// <summary>
        /// 按当前固定区域和待写入的原始字节生成 RFID 写入指令参数。
        /// </summary>
        /// <param name="data">待写入的原始字节，长度必须等于固定区域字节数</param>
        /// <returns>绑定当前设备地址、固定区域和写入数据的写入指令参数</returns>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> 为空时抛出。</exception>
        /// <exception cref="ArgumentException">写入字节数与固定区域字节数不一致时抛出。</exception>
        public WriteRFID_Param CreateWriteParam(byte[] data)
        {
            Validate();
            if (data is null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.Length != RegionLengthBytes)
            {
                throw new ArgumentException(
                    $"写入数据长度必须与固定区域长度 {RegionLengthBytes} 字节一致，实际为 {data.Length} 字节。",
                    nameof(data));
            }

            return new WriteRFID_Param
            {
                DeviceAddress = DeviceAddress,
                StartRegisterAddress = (ushort)(StartOffsetBytes / 2),
                RegisterCount = RegionLengthBytes / 2,
                Data = data
            };
        }

        /// <summary>
        /// 序列化当前 RFID 参数，用于保存到出厂配置。
        /// </summary>
        public byte[] ToBytes() => JsonObjConvert.ToJSonBytes(this);

        /// <summary>
        /// 从出厂配置序列化数据还原当前 RFID 参数；空数据保持默认值。
        /// </summary>
        public void FromBytes(byte[] data)
        {
            if (data is { Length: > 0 })
                JsonObjConvert.PopulateObject(data, this);
        }
    }
}
