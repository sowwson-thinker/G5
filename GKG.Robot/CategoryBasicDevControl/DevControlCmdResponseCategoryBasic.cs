using GKG.ElectronicControl;
using Griffins.ImeIOT.Generic.DevControlCmd;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    /// <summary>
    /// 单轴绝对运动指令返回
    /// </summary>
    public class SingleAxisGoHome_Response : DevControlCmd_Response_Base
    {
        public AxisHomeCommandResponse Response { get; set; } = new AxisHomeCommandResponse(0);
        public SingleAxisGoHome_Response(AxisHomeCommandResponse response)
        {
            Response = response;
        }
    }
    /// <summary>
    /// 单轴绝对运动指令返回
    /// </summary>
    public class SingleAxisAbsoluteMove_Response : DevControlCmd_Response_Base
    {
        public AbsoluteMoveCommandResponse Response { get; set; } = new AbsoluteMoveCommandResponse(0);
        public SingleAxisAbsoluteMove_Response(AbsoluteMoveCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 单轴相对运动指令返回
    /// </summary>
    public class SingleAxisRelativeMove_Response : DevControlCmd_Response_Base
    {
        public RelativeMoveCommandResponse Response { get; set; } = new RelativeMoveCommandResponse(0);
        public SingleAxisRelativeMove_Response(RelativeMoveCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 单轴连续运动指令返回
    /// </summary>
    public class SingleAxisVelocityMove_Response : DevControlCmd_Response_Base
    {
        public VelocityMoveCommandResponse Response { get; set; } = new VelocityMoveCommandResponse(0);
        public SingleAxisVelocityMove_Response(VelocityMoveCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 单轴停止指令返回
    /// </summary>
    public class SingleAxisStop_Response : DevControlCmd_Response_Base
    {
        public AxisStopCommandResponse Response { get; set; } = new AxisStopCommandResponse(0);
        public SingleAxisStop_Response(AxisStopCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 三轴圆弧插补指令返回
    /// </summary>
    public class ThreeAxisCircularInterpolation_Response : DevControlCmd_Response_Base
    {
        public ThreeAxisCircularInterpolationCommandResponse Response { get; set; } = new ThreeAxisCircularInterpolationCommandResponse(0);
        public ThreeAxisCircularInterpolation_Response(ThreeAxisCircularInterpolationCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 三轴直线插补指令返回
    /// </summary>
    public class ThreeAxisLinearInterpolation_Response : DevControlCmd_Response_Base
    {
        public ThreeAxisLinearInterpolationCommandResponse Response { get; set; } = new ThreeAxisLinearInterpolationCommandResponse(0);
        public ThreeAxisLinearInterpolation_Response(ThreeAxisLinearInterpolationCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 二轴圆弧插补指令返回
    /// </summary>
    public class TwoAxisCircularInterpolation_Response : DevControlCmd_Response_Base
    {
        public TwoAxisCircularInterpolationCommandResponse Response { get; set; } = new TwoAxisCircularInterpolationCommandResponse(0);
        public TwoAxisCircularInterpolation_Response(TwoAxisCircularInterpolationCommandResponse response)
        {
            Response = response;
        }
    }

    /// <summary>
    /// 二轴直线插补指令返回
    /// </summary>
    public class TwoAxisLinearInterpolation_Response : DevControlCmd_Response_Base
    {
        public TwoAxisLinearInterpolationCommandResponse Response { get; set; } = new TwoAxisLinearInterpolationCommandResponse(0);
        public TwoAxisLinearInterpolation_Response(TwoAxisLinearInterpolationCommandResponse response)
        {
            Response = response;
        }
    }

    public class SearchMark_Response : DevControlCmd_Response_Base
    {
        public SearchMarkResult Response { get; set; } = new SearchMarkResult();
        public SearchMark_Response(SearchMarkResult response)
        {
            Response = response;
        }
    }

    public class GetFlyingRst_Response : DevControlCmd_Response_Base
    {
        public FlyingRst Response { get; set; }
        public GetFlyingRst_Response(FlyingRst response)
        {
            Response = response;
        }
    }

    public class GrabOne_Response : DevControlCmd_Response_Base
    {
    }

    public class CreateModel_Response : DevControlCmd_Response_Base
    {
    }

    public class SearchBlob_Response : DevControlCmd_Response_Base
    {
        public TwoDResultBase Response { get; set; }
        public SearchBlob_Response(TwoDResultBase response)
        {
            Response = response;
        }
    }

    public class CalibrateFor9Pt_Response : DevControlCmd_Response_Base
    {
        public CalibrateFor9PtRespose Response { get; set; }
        public CalibrateFor9Pt_Response(CalibrateFor9PtRespose response)
        {
            Response = response;
        }
    }

    public class CalibForFlying_Response : DevControlCmd_Response_Base
    {
    }

    public class CoordinateTransform_Response : DevControlCmd_Response_Base
    {
        public CoordinateTransformResponse Response { get; set; }
        public CoordinateTransform_Response(CoordinateTransformResponse response)
        {
            Response = response;
        }
    }

    public class ScanCode_Response : DevControlCmd_Response_Base
    {
        public ScanCodeResult Response { get; set; }
        public ScanCode_Response(ScanCodeResult response)
        {
            Response = response;
        }
    }

    public class SetIOInstance_Response : DevControlCmd_Response_Base
    {
    }

    /// <summary>
    /// IO 输出置位指令返回
    /// </summary>
    public class SetIOOutput_Response : DevControlCmd_Response_Base
    {
    }

    /// <summary>
    /// IO 输入读取指令返回
    /// </summary>
    public class GetIOInput_Response : DevControlCmd_Response_Base
    {
        /// <summary>
        /// 读取到的输入电平
        /// </summary>
        public bool Level { get; set; }

        public GetIOInput_Response(bool level)
        {
            Level = level;
        }
    }

    /// <summary>
    /// IO 输入等待指令返回
    /// </summary>
    public class WaitIOInput_Response : DevControlCmd_Response_Base
    {
        /// <summary>
        /// 是否在超时前等到期望电平
        /// </summary>
        public bool IsMatched { get; set; }

        /// <summary>
        /// 结束时读到的电平（超时时可用来判断卡在哪个状态）
        /// </summary>
        public bool LastLevel { get; set; }

        public WaitIOInput_Response(bool isMatched, bool lastLevel)
        {
            IsMatched = isMatched;
            LastLevel = lastLevel;
        }
    }

    /// <summary>
    /// RFID 读头连接指令返回。
    /// </summary>
    public class ConnectRFID_Response : DevControlCmd_Response_Base
    {
        /// <summary>
        /// 读头是否可在指定设备地址正常通信
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 探测失败原因；成功时为空字符串
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        public ConnectRFID_Response(bool success, string errorMessage)
        {
            Success = success;
            ErrorMessage = errorMessage ?? string.Empty;
        }
    }

    /// <summary>
    /// RFID 标签内存读取指令返回。
    /// </summary>
    public class ReadRFID_Response : DevControlCmd_Response_Base
    {
        /// <summary>
        /// 读取到的原始字节，按读头返回顺序排列，长度为请求寄存器数量的两倍
        /// </summary>
        public byte[] Data { get; set; } = Array.Empty<byte>();

        public ReadRFID_Response(byte[] data)
        {
            Data = data ?? Array.Empty<byte>();
        }
    }

    /// <summary>
    /// RFID 标签内存写入指令返回。
    /// </summary>
    public class WriteRFID_Response : DevControlCmd_Response_Base
    {
    }
}
