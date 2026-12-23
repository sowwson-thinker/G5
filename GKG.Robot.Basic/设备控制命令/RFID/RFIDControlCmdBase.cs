using Griffins.ImeIOT.Generic.DevControlCmd;

namespace GKG.Robot
{
    /// <summary>
    /// RFID 控制指令基类。
    /// 串口参数来自通用串口类 <see cref="SerialPortRobot"/>，读头连接由 RFID 读头设备 <see cref="RFIDReaderDevice"/> 持有的
    /// <see cref="RFIDReaderSession"/> 管理；指令只校验参数并调用读写方法，不直接创建或释放读头。
    /// </summary>
    internal abstract class RFIDControlCmdBase
    {
        /// <summary>
        /// RFID 读头设备持有的读头会话
        /// </summary>
        protected readonly RFIDReaderSession ReaderSession;

        protected RFIDControlCmdBase(RFIDReaderSession readerSession)
        {
            ReaderSession = readerSession ?? throw new ArgumentNullException(nameof(readerSession));
        }

        /// <summary>
        /// 校验并取指令参数（类型不匹配统一抛异常，不再静默返回）
        /// </summary>
        /// <typeparam name="T">期望的参数类型</typeparam>
        /// <param name="param">实际传入的参数</param>
        /// <param name="cmdID">指令ID（用于异常信息）</param>
        /// <returns>转换后的参数</returns>
        protected static T RequireParam<T>(DevControlCmd_Param_Base param, string cmdID) where T : DevControlCmd_Param_Base
        {
            if (param is T typedParam)
            {
                return typedParam;
            }

            throw new InvalidOperationException($"执行{cmdID}指令但参数类型不匹配（实际：{param?.GetType().Name ?? "null"}）");
        }
    }
}
