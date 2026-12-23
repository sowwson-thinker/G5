using GKG.Robot;
using Griffins;
using Griffins.PF;

namespace GKG
{
    /// <summary>
    /// 串口设备专用的互斥消息请求：携带完整通用串口参数和设备类型，请求电气管理创建对应的串口类派生实现并加入命令执行器。
    /// 与轴/IO 的 RobotDriverByAxisIdsRequest 相互独立，不携带轴、IO 点位或运控卡信息。
    /// </summary>
    public class SerialPortDriverRequest : MutualInfoBase
    {
        /// <summary>
        /// 串口执行器请求的互斥消息种类ID。
        /// </summary>
        public static readonly GriffinsInfoKindID InfoKindID = new GriffinsInfoKindID("{76C2BAAE-C626-4A99-9DAC-10DCC0895C7F}");

        /// <summary>
        /// 创建空请求实例，供反序列化使用。
        /// </summary>
        public SerialPortDriverRequest()
        {
        }

        /// <summary>
        /// 按所属方标识、通用串口参数和设备类型创建串口执行器请求，请求中保存参数的独立副本。
        /// </summary>
        /// <param name="ownerId">请求方实例标识；电气管理按此标识持有并释放对应串口设备</param>
        /// <param name="serialPortParameters">完整通用串口参数</param>
        /// <param name="deviceType">设备类型标识；电气管理据此创建对应的串口类派生实现</param>
        public SerialPortDriverRequest(SerialPortParameters serialPortParameters, string deviceType, Guid ownerId)
        {
            ArgumentNullException.ThrowIfNull(serialPortParameters);
            if (ownerId == Guid.Empty)
            {
                throw new ArgumentException("串口设备所属方标识不能为空。", nameof(ownerId));
            }

            if (string.IsNullOrWhiteSpace(deviceType))
            {
                throw new ArgumentException("串口设备类型标识不能为空。", nameof(deviceType));
            }

            SerialPortParameters = serialPortParameters.Clone();
            DeviceType = deviceType.Trim();
            OwnerId = ownerId;
        }

        /// <summary>
        /// 请求方实例标识；同一标识重新请求时电气管理先释放旧串口设备。
        /// </summary>
        public Guid OwnerId { get; set; }

        /// <summary>
        /// 创建对应串口类所需的完整通用串口参数（串口名、波特率、数据位、停止位、校验、流控、信号线、超时和缓冲区）。
        /// </summary>
        public SerialPortParameters SerialPortParameters { get; set; } = new SerialPortParameters();

        /// <summary>
        /// 电气管理应创建的串口设备实现类型，见 <see cref="SerialPortDeviceTypes"/>。
        /// 通用串口类 <see cref="SerialPortRobot"/> 本身不感知该标识。
        /// </summary>
        public string DeviceType { get; set; } = string.Empty;
    }
}
