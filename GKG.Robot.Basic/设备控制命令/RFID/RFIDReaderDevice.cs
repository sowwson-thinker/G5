using Griffins.ImeIOT.Generic.DevControlCmd;
using System;

namespace GKG.Robot
{
    /// <summary>
    /// RFID 读头设备：继承通用串口类 <see cref="SerialPortRobot"/> 复用完整串口参数和打开/关闭/释放生命周期，
    /// 在设备层实现 <see cref="DevControlCmdIDs.ConnectRFID"/>、<see cref="DevControlCmdIDs.ReadRFID"/> 和
    /// <see cref="DevControlCmdIDs.WriteRFID"/> 指令。实例由电气管理创建、连接和销毁。
    /// 通用串口类本身不包含任何 RFID 逻辑。
    /// </summary>
    public sealed class RFIDReaderDevice : SerialPortRobot, ISerialPortDevice
    {
        /// <summary>
        /// 绑定该设备串口的读头会话，负责思古读写器连接、重连和分批收发。
        /// </summary>
        private readonly RFIDReaderSession readerSession;

        /// <summary>
        /// 按完整串口参数创建 RFID 读头串口设备。构造时只校验并保存参数副本，不打开物理串口。
        /// </summary>
        /// <param name="serialPortParameters">完整串口参数</param>
        /// <exception cref="ArgumentNullException"><paramref name="serialPortParameters"/> 为空时抛出。</exception>
        /// <exception cref="ArgumentException">串口参数不合法时抛出。</exception>
        public RFIDReaderDevice(SerialPortParameters serialPortParameters)
            : base(serialPortParameters)
        {
            readerSession = new RFIDReaderSession(GetParametersSnapshot());
        }

        /// <inheritdoc />
        public IDevControlCmd? CreateCommand(string cmdID)
        {
            return cmdID switch
            {
                DevControlCmdIDs.ConnectRFID => new ConnectRFID(readerSession),
                DevControlCmdIDs.ReadRFID => new ReadRFID(readerSession),
                DevControlCmdIDs.WriteRFID => new WriteRFID(readerSession),
                _ => null
            };
        }

        /// <summary>
        /// 按绑定的串口波特率等参数建立思古 SDK 主站连接；具体物理串口配置能力由思古 SDK 提供。
        /// </summary>
        protected override void ConnectTransport()
        {
            readerSession.Connect();
        }

        /// <summary>
        /// 关闭思古 SDK 主站连接但保留实例，允许之后重新连接。
        /// </summary>
        protected override void DisconnectTransport()
        {
            readerSession.Disconnect();
        }

        /// <summary>
        /// 释放思古 SDK 主站及其串口资源；释放后该实例不能再次使用。
        /// </summary>
        protected override void DisposeTransport()
        {
            readerSession.Dispose();
        }

        /// <summary>
        /// 查询思古 SDK 主站是否已连接。
        /// </summary>
        protected override bool IsTransportConnected()
        {
            return readerSession.IsConnected;
        }

        /// <summary>
        /// 思古 SDK 不暴露原始字节流接口，RFID 通信只通过读写指令执行。
        /// </summary>
        protected override int ReadTransport(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException("RFID 读头设备不支持直接读取原始字节，请使用 RFID 设备控制指令。");
        }

        /// <summary>
        /// 思古 SDK 不暴露原始字节流接口，RFID 通信只通过读写指令执行。
        /// </summary>
        protected override void WriteTransport(byte[] data)
        {
            throw new NotSupportedException("RFID 读头设备不支持直接写入原始字节，请使用 RFID 设备控制指令。");
        }

        /// <summary>
        /// 思古 SDK 不暴露原始接收缓冲区清空接口。
        /// </summary>
        protected override void DiscardInBufferTransport()
        {
            throw new NotSupportedException("RFID 读头设备不支持直接清空原始接收缓冲区。");
        }

        /// <summary>
        /// 思古 SDK 不暴露原始发送缓冲区清空接口。
        /// </summary>
        protected override void DiscardOutBufferTransport()
        {
            throw new NotSupportedException("RFID 读头设备不支持直接清空原始发送缓冲区。");
        }
    }
}
