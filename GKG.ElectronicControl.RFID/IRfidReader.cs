// 本文件定义 RFID 读写器的统一连接与标签寄存器读写接口。

namespace GKG.ElectronicControl.RFID;

/// <summary>定义 RFID 读写器的连接、版本查询及标签寄存器读写操作。</summary>
/// <remarks>
/// 调用方建立连接后, 按读头设备地址和标签寄存器范围读写原始字节.
/// 功能头负责固定区域及字节与文本的转换, 标签文本可交给 <see cref="Protocol.IRfidTagCodec"/> 解析.
/// </remarks>
public interface IRfidReader : IDisposable
{
    /// <summary>指示当前读写器实例是否已建立底层通信连接。</summary>
    bool IsConnected { get; }

    /// <summary>建立底层通信连接；具体驱动可以在连接时验证配置的设备是否在线。</summary>
    /// <exception cref="IOException">底层串口或通信连接建立失败时抛出。</exception>
    void Connect();

    /// <summary>释放当前通信连接；重复调用是安全的。</summary>
    void Disconnect();

    /// <summary>读取指定读头的软、硬件版本。</summary>
    /// <param name="deviceId">读头在通信链路上的设备地址。</param>
    /// <returns>读头返回的软、硬件版本原始字节。</returns>
    /// <exception cref="InvalidOperationException">尚未建立连接或实例已释放时抛出。</exception>
    /// <exception cref="IOException">读头通信失败时抛出。</exception>
    RfidReaderVersion GetVersion(byte deviceId);

    /// <summary>从标签内存读取连续的 16 位寄存器。</summary>
    /// <param name="deviceId">读头在通信链路上的设备地址。</param>
    /// <param name="startRegisterAddress">标签内存起始寄存器地址，不是字节偏移。</param>
    /// <param name="registerCount">要读取的寄存器数量，不能为 0。</param>
    /// <returns>按读头返回顺序排列的数据；成功时长度为寄存器数量的两倍。</returns>
    /// <remarks>具体驱动应在内部处理单次传输数量限制；读写失败时抛出异常，不返回不完整数据。</remarks>
    byte[] ReadTagMemory(byte deviceId, ushort startRegisterAddress, ushort registerCount);

    /// <summary>从指定寄存器地址开始写入标签内存。</summary>
    /// <param name="deviceId">读头在通信链路上的设备地址。</param>
    /// <param name="startRegisterAddress">标签内存起始寄存器地址，不是字节偏移。</param>
    /// <param name="registerCount">要写入的寄存器数量，不能为 0。</param>
    /// <param name="data">待写入的原始字节，长度必须等于寄存器数量的两倍。</param>
    /// <remarks>数据较长时驱动可能分批写入；失败时此前成功的批次不会自动回滚。</remarks>
    void WriteTagMemory(byte deviceId, ushort startRegisterAddress, ushort registerCount, byte[] data);
}

/// <summary>读头返回的软、硬件版本原始数据。</summary>
/// <remarks>同一次版本查询返回的两个字节序列分别保存, 便于按读头型号解释版本号.</remarks>
/// <param name="FirmwareVersion">软件版本字节；具体格式由读头型号决定。</param>
/// <param name="HardwareVersion">硬件版本字节；具体格式由读头型号决定。</param>
public sealed record RfidReaderVersion(ReadOnlyMemory<byte> FirmwareVersion, ReadOnlyMemory<byte> HardwareVersion);