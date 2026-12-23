using Griffins.ImeIOT.Generic.DevControlCmd;

namespace GKG.Robot
{
    /// <summary>
    /// 可由 <c>BasicRobot</c> 挂接的设备控制指令提供者契约，由具体串口设备实现（通常继承通用串口类 <see cref="SerialPortRobot"/>）。
    /// 设备对象由电气管理创建并显式加入 <c>BasicRobot</c>；<c>BasicRobot</c> 只负责按指令 ID 路由到对象，
    /// 不创建设备或串口，不打开连接，也不释放该对象。连接、断开和销毁均由电气管理负责。
    /// </summary>
    public interface ISerialPortDevice
    {
        /// <summary>
        /// 按设备控制指令 ID 创建对应的命令对象；本设备不支持该指令时返回 null。
        /// 命令对象由串口对象提供协议实现，并共享该对象管理的连接会话。
        /// </summary>
        /// <param name="cmdID">设备控制指令 ID（例如 ConnectRFID、ReadRFID、WriteRFID 或其他串口设备指令）</param>
        /// <returns>设备支持该指令时返回可执行的命令对象，否则返回 null</returns>
        IDevControlCmd? CreateCommand(string cmdID);
    }
}
