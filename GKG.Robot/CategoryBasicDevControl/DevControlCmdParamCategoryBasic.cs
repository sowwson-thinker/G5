using GKG.ElectronicControl;
using GKG.MotionControl;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;

namespace GKG.Robot
{
    /// <summary>
    /// 单轴绝对运动指令参数
    /// </summary>
    public class SingleAxisGoHome_Param : DevControlCmd_Param_Base
    {
        public Guid AxisGuid { get; set; }
    }
    /// <summary>
    /// 单轴绝对运动指令参数
    /// </summary>
    public class SingleAxisAbsoluteMove_Param : DevControlCmd_Param_Base
    {
        public AbsoluteMoveInstruction CommandParam { get; set; }
    }

    /// <summary>
    /// 单轴相对运动指令参数
    /// </summary>
    public class SingleAxisRelativeMove_Param : DevControlCmd_Param_Base
    {
        public RelativeMoveInstruction CommandParam { get; set; }
    }

    /// <summary>
    /// 单轴连续运动指令参数
    /// </summary>
    public class SingleAxisVelocityMove_Param : DevControlCmd_Param_Base
    {
        public ContinueMoveInstruction CommandParam { get; set; }
    }

    /// <summary>
    /// 单轴停止指令参数
    /// </summary>
    public class SingleAxisStop_Param : DevControlCmd_Param_Base
    {
        public StopMoveInstruction CommandParam { get; set; }
    }

    

    /// <summary>
    /// 三轴圆弧插补指令参数
    /// </summary>
    public class ThreeAxisCircularInterpolation_Param : DevControlCmd_Param_Base
    {
        public ThreeAxisCircularInterpolationParam CommandParam { get; set; }
    }

    /// <summary>
    /// 三轴直线插补指令参数
    /// </summary>
    public class ThreeAxisLinearInterpolation_Param : DevControlCmd_Param_Base
    {
        public ThreeAxisLinearInterpolationParam CommandParam { get; set; }
    }

    /// <summary>
    /// 二轴圆弧插补指令参数
    /// </summary>
    public class TwoAxisCircularInterpolation_Param : DevControlCmd_Param_Base
    {
        public TwoAxisCircularInterpolationParam CommandParam { get; set; }
    }

    /// <summary>
    /// 二轴直线插补指令参数
    /// </summary>
    public class TwoAxisLinearInterpolation_Param : DevControlCmd_Param_Base
    {
        public TwoAxisLinearInterpolationParam CommandParam { get; set; }
    }

    public abstract class VisionParam_Base : DevControlCmd_Param_Base
    {
        public VisionID VisionID { get; set; }
    }

    public class SearchMark_Param : VisionParam_Base
    {
        public SearchMarkParams CommandParam { get; set; } = new SearchMarkParams();
    }

    public class GetFlyingRst_Param : VisionParam_Base
    {
    }

    public class GrabOne_Param : VisionParam_Base
    {
    }

    public class CreateModel_Param : VisionParam_Base
    {
        public SearchMarkParams CommandParam { get; set; } = new SearchMarkParams();
    }

    public class SearchBlob_Param : VisionParam_Base
    {
        public SearchBlobParams CommandParam { get; set; } = new SearchBlobParams();
    }

    public class CalibrateFor9Pt_Param : VisionParam_Base
    {
        public SearchMarkParams CommandParam { get; set; } = new SearchMarkParams();
    }

    public class CalibForFlying_Param : VisionParam_Base
    {
        public SearchMarkParams CommandParam { get; set; } = new SearchMarkParams();
    }

    public class CoordinateTransform_Param : VisionParam_Base
    {
        public CoordinateTransformParams CommandParam { get; set; } = null!;
    }

    public class ScanCode_Param : VisionParam_Base
    {
        public ScanCodeParams CommandParam { get; set; } = new ScanCodeParams();
    }

    public class SetIOInstance_Param : VisionParam_Base
    {
        public SetIOInstanceParams CommandParam { get; set; } = null!;
    }

    /// <summary>
    /// IO 输出置位指令参数
    /// </summary>
    public class SetIOOutput_Param : DevControlCmd_Param_Base
    {
        /// <summary>
        /// IO 点位 GUID（平台 IO 表中的点位 ID）
        /// </summary>
        public Guid IOGuid { get; set; }

        /// <summary>
        /// 输出电平
        /// </summary>
        public bool Level { get; set; }
    }

    /// <summary>
    /// IO 输入读取指令参数
    /// </summary>
    public class GetIOInput_Param : DevControlCmd_Param_Base
    {
        /// <summary>
        /// IO 点位 GUID（平台 IO 表中的点位 ID）
        /// </summary>
        public Guid IOGuid { get; set; }
    }

    /// <summary>
    /// IO 输入等待指令参数（等某个输入点位到达指定电平）
    /// </summary>
    public class WaitIOInput_Param : DevControlCmd_Param_Base
    {
        /// <summary>
        /// IO 点位 GUID（平台 IO 表中的点位 ID）
        /// </summary>
        public Guid IOGuid { get; set; }

        /// <summary>
        /// 期望电平
        /// </summary>
        public bool Level { get; set; }

        /// <summary>
        /// 超时(ms)，默认 3000
        /// </summary>
        public int TimeoutMs { get; set; } = 3000;

        /// <summary>
        /// 轮询间隔(ms)，默认 10
        /// </summary>
        public int PollIntervalMs { get; set; } = 10;
    }

    /// <summary>
    /// RFID 读头连接指令参数。
    /// 串口连接由电气管理持有，功能头只指定要确认在线的读头设备地址。
    /// </summary>
    public class ConnectRFID_Param : DevControlCmd_Param_Base
    {
        /// <summary>
        /// 读头在通信链路上的设备地址
        /// </summary>
        public byte DeviceAddress { get; set; }
    }

    /// <summary>
    /// RFID 标签内存读取指令参数。
    /// 串口参数在电气管理创建 RFID 读头设备（继承通用串口类）时绑定，这里只携带 RFID 设备地址和目标寄存器区域。
    /// </summary>
    public class ReadRFID_Param : DevControlCmd_Param_Base
    {
        /// <summary>
        /// 读头在通信链路上的设备地址，不是标签存储地址
        /// </summary>
        public byte DeviceAddress { get; set; }

        /// <summary>
        /// 标签内存起始寄存器地址（不是字节偏移）
        /// </summary>
        public ushort StartRegisterAddress { get; set; }

        /// <summary>
        /// 要读取的连续寄存器数量，必须大于 0；与起始地址之和不能超过 65536 个寄存器
        /// </summary>
        public int RegisterCount { get; set; }
    }

    /// <summary>
    /// RFID 标签内存写入指令参数。
    /// 串口参数在电气管理创建 RFID 读头设备（继承通用串口类）时绑定，写入数据为原始字节，不做编码或字节序转换。
    /// </summary>
    public class WriteRFID_Param : DevControlCmd_Param_Base
    {
        /// <summary>
        /// 读头在通信链路上的设备地址，不是标签存储地址
        /// </summary>
        public byte DeviceAddress { get; set; }

        /// <summary>
        /// 标签内存起始寄存器地址（不是字节偏移）
        /// </summary>
        public ushort StartRegisterAddress { get; set; }

        /// <summary>
        /// 要写入的连续寄存器数量，必须大于 0，且与起始地址之和不能超过 65536 个寄存器；<see cref="Data"/> 长度必须等于寄存器数量的两倍
        /// </summary>
        public int RegisterCount { get; set; }

        /// <summary>
        /// 待写入的原始字节，长度必须等于 <see cref="RegisterCount"/> 的两倍
        /// </summary>
        public byte[] Data { get; set; } = Array.Empty<byte>();
    }
}
