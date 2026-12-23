// 本文件定义思古 RFID 读头的连接参数。

namespace GKG.ElectronicControl.RFID;

/// <summary>思古 HF Modbus 读头的串口连接参数。</summary>
/// <remarks>
/// <see cref="SygoleRfidReader.Connect"/> 打开串口后, 会用这里的设备地址查询版本以确认通信.
/// 后续读写时单独指定目标设备地址和寄存器范围, 同一组连接参数可用于不同规格的标签.
/// </remarks>
/// <param name="PortName">连接读头的串口名称，例如 COM3。</param>
/// <param name="BaudRate">串口波特率，必须与读头当前配置一致。</param>
/// <param name="DeviceAddress">连接后用于确认读头在线的设备地址。</param>
public sealed record SygoleRfidConnectionOptions(string PortName, int BaudRate, byte DeviceAddress);
