using Griffins.ImeIOT.Generic.MotionControl;

namespace GKG.ElectronicControl
{
    public static class MotionControlCategoryBaseCmdIds
    {
        public const string IniMotionCard = nameof(IniMotionCard);
        public const string CloseMotionCard = nameof(CloseMotionCard);
        public const string SetFactoryParameters = nameof(SetFactoryParameters);
        public const string GetCardSoftVersion = nameof(GetCardSoftVersion);
        public const string LockAxis = nameof(LockAxis);
        public const string UnLockAxis = nameof(UnLockAxis);
        public const string GetAxisState = nameof(GetAxisState);
        public const string AbsoluteMove = nameof(AbsoluteMove);
        public const string RelativeMove = nameof(RelativeMove);
        public const string VelocityMove = nameof(VelocityMove);
        public const string AxisStop = nameof(AxisStop);
        public const string AxisHome = nameof(AxisHome);
        public const string AxisEnabled = nameof(AxisEnabled);
        public const string GetAxisPos = nameof(GetAxisPos);
        public const string SetAxisPos = nameof(SetAxisPos);
        public const string WaitAxisStop = nameof(WaitAxisStop);
        public const string ClearAxisAlarm = nameof(ClearAxisAlarm);
        public const string SetAxisSoftLimit = nameof(SetAxisSoftLimit);
        public const string GetAxisSoftLimit = nameof(GetAxisSoftLimit);
        public const string GetAxisPlanSpeed = nameof(GetAxisPlanSpeed);
        public const string GetAxisActualSpeed = nameof(GetAxisActualSpeed);
        public const string TwoAxisLinearInterpolation = nameof(TwoAxisLinearInterpolation);
        public const string ThreeAxisLinearInterpolation = nameof(ThreeAxisLinearInterpolation);
        public const string TwoAxisCircularInterpolation = nameof(TwoAxisCircularInterpolation);
        public const string ThreeAxisCircularInterpolation = nameof(ThreeAxisCircularInterpolation);
        public const string SetAxisMoveParameter = nameof(SetAxisMoveParameter);
        public const string GetInputState = nameof(GetInputState);
        public const string GetOutputState = nameof(GetOutputState);
        public const string GetInOutputState = nameof(GetInOutputState);
        public const string SetOutputState = nameof(SetOutputState);
        public const string GetInputNum = nameof(GetInputNum);
        public const string GetOutputNum = nameof(GetOutputNum);
        public const string GetInOutputNum = nameof(GetInOutputNum);
        public const string SetInOutputNum = nameof(SetInOutputNum);
        public const string WaitCrdMoveDone = nameof(WaitCrdMoveDone);

    }

    public class IniMotionCardCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int CardNo { get; set; } 
        public IniMotionCardCommandParam(int cardNo)
        {
            CardNo = cardNo;
        }
    }
    public class CloseMotionCardCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int CardNo { get; set; }
        public CloseMotionCardCommandParam(int cardNo)
        {
            CardNo = cardNo;
        }
    }
    public class SetFactoryParametersCmdParam : MotionControl_Cmd_Param_Base
    {
        public MotionControlFactoryParameters MotionControlFactoryParameters { get; set; }
        public SetFactoryParametersCmdParam(MotionControlFactoryParameters motionControlFactoryParameters)
        {
            MotionControlFactoryParameters = motionControlFactoryParameters;
        }
    }
    public class GetCardSoftVersionCommandParam : MotionControl_Cmd_Param_Base { }
    public class GetCardSoftVersionCommandResponse : MotionControl_Cmd_Response_Base 
    {
        public GetCardSoftVersionCommandResponse(int version)
        {
            Version = version;
        }

        public int Version {  get; set; }
    }

    public class LockAxisCommandParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get;set; }
        public int TimeOut { get; set; }
        public LockAxisCommandParam(int axis, int timeout)
        {
            Axis = axis;
            TimeOut = timeout;
        }
    }
    public class LockAxisCommandResult : MotionControl_Cmd_Response_Base
    {
        public LockAxisCommandResult(Guid axisGuid)
        {
            AxisGuid = axisGuid;
        }
        public Guid AxisGuid {  get; set; }
    }

    public class UnLockAxisCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public UnLockAxisCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }

    public class GetAxisStateByAxisCommandParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get; set; }
        public MotionControlAxisStatus MotionStatus { get; set; }

        public GetAxisStateByAxisCommandParam(int axis, MotionControlAxisStatus motionStatus)
        {
            Axis = axis;
            MotionStatus = motionStatus;
        }
    }

    public class GetAxisStateByGuidCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public MotionControlAxisStatus MotionStatus { get; set; }
        public GetAxisStateByGuidCommandParam(Guid guid, MotionControlAxisStatus motionStatus)
        {
            Guid = guid;
            MotionStatus = motionStatus;
        }
    }

    public class AbsoluteMoveCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public int MotionType { get; set; }
        public double Pos { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public AbsoluteMoveCommandParam(Guid guid,int motionType, double pos, double startSpeed, double maxSpeed, double accTimeT,double decTimeT, double accTimeS, double decTimeS)
        {
            Guid = guid;
            MotionType = motionType;
            Pos = pos;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = accTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class RelativeMoveCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public int MotionType { get; set; }
        public double Pos { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public RelativeMoveCommandParam(Guid guid, int motionType, double pos, double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            Guid = guid;
            MotionType = motionType;
            Pos = pos;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = accTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class VelocityMoveCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public int MotionType { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public VelocityMoveCommandParam(Guid guid, int motionType, double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            Guid = guid;
            MotionType = motionType;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = accTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class AxisStopCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public MotionControlAxisStopTypeConstants MotionStopType { get; set; }
        public AxisStopCommandParam(Guid guid, MotionControlAxisStopTypeConstants motionStopType)
        {
            Guid = guid;
            MotionStopType = motionStopType;
        }
    }

    public class AxisStopByNoCommandParam : MotionControl_Cmd_Param_Base
    {
        public int AxisNo { get; set; }
        public MotionControlAxisStopTypeConstants MotionStopType { get; set; }
        public AxisStopByNoCommandParam(int axisNo, MotionControlAxisStopTypeConstants motionStopType)
        {
            AxisNo = axisNo;
            MotionStopType = motionStopType;
        }
    }

    public class AxisHomeCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public AxisHomeCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }

    public class AxisEnabledCommandParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get; set; }
        public bool IsEnabled { get; set; }
        public AxisEnabledCommandParam(int axis, bool isEnabled)
        {
            Axis = axis;
            IsEnabled = isEnabled;
        }
    }

    public class GetAxisPosByAxisCommandParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get; set; }
        public MotionControlAxisPositionType MotionAxisType { get; set; }
        public GetAxisPosByAxisCommandParam(int axis, MotionControlAxisPositionType motionAxisType)
        {
            Axis = axis;
            MotionAxisType = motionAxisType;
        }
    }

    public class GetAxisPosByGuidCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public MotionControlAxisPositionType MotionAxisType { get; set; }
        public GetAxisPosByGuidCommandParam(Guid guid, MotionControlAxisPositionType motionAxisType)
        {
            Guid = guid;
            MotionAxisType = motionAxisType;
        }
    }

    public class SetAxisPosCommandParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get; set; }
        public double AxisPos { get; set; }

        /// <summary>
        /// 设置的位置类型：默认指令位置；编码器位置用于里程计数清零等场景。
        /// </summary>
        public MotionControlAxisPositionType PositionType { get; set; } = MotionControlAxisPositionType.Command;

        public SetAxisPosCommandParam(int axis, double axisPos)
        {
            Axis = axis;
            AxisPos = axisPos;
        }

        public SetAxisPosCommandParam(int axis, double axisPos, MotionControlAxisPositionType positionType)
        {
            Axis = axis;
            AxisPos = axisPos;
            PositionType = positionType;
        }
    }

    public class WaitAxisStopCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public int TimeOut { get; set; }
        public WaitAxisStopCommandParam(Guid guid, int timeOut)
        {
            Guid = guid;
            TimeOut = timeOut;
        }
    }

    public class ClearAxisAlarmCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public ClearAxisAlarmCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }

    public class SetAxisSoftLimitCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public MotionControlAxisSoftLimit MotionAxisSoft { get; set; }
        public SetAxisSoftLimitCommandParam(Guid guid, MotionControlAxisSoftLimit motionAxisSoft)
        {
            Guid = guid;
            MotionAxisSoft = motionAxisSoft;
        }
    }

    public class GetAxisSoftLimitByAxisCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int Axis { get; set; }
        public GetAxisSoftLimitByAxisCommandParam(int axis)
        {
            Axis = axis;
        }
    }
    public class GetAxisSoftLimitByGuidCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public GetAxisSoftLimitByGuidCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }
    public class GetAxisPlanSpeedByAxisCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int Axis { get; set; }
        public GetAxisPlanSpeedByAxisCommandParam(int axis)
        {
            Axis = axis;
        }
    }
    public class GetAxisPlanSpeedByGuidCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public GetAxisPlanSpeedByGuidCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }
    public class GetAxisActualSpeedByGuidCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public GetAxisActualSpeedByGuidCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }
    public class GetAxisActualSpeedByAxisCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int Axis { get; set; }
        public GetAxisActualSpeedByAxisCommandParam(int axis)
        {
            Axis = axis;
        }
    }

    public class TwoAxisLinearInterpolationCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] Guids { get; set; }
        public int CoordinateSystemNo { get; set; }
        public double[] TargetPos { get; set; }
        public int MotionType { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public TwoAxisLinearInterpolationCommandParam(Guid[] guids, int coordinateSystemNo, double[] targetPos, int motionType, double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            Guids = guids;
            CoordinateSystemNo = coordinateSystemNo;
            TargetPos = targetPos;
            MotionType = motionType;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = decTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class ThreeAxisLinearInterpolationCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] Guids { get; set; }
        public int CoordinateSystemNo { get; set; }
        public double[] TargetPos { get; set; }
        public int MotionType { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public ThreeAxisLinearInterpolationCommandParam(Guid[] guids, int coordinateSystemNo, double[] targetPos, int motionType, double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            Guids = guids;
            CoordinateSystemNo = coordinateSystemNo;
            TargetPos = targetPos;
            MotionType = motionType;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = decTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class TwoAxisCircularInterpolationCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] Guids { get; set; }
        public int CoordinateSystemNo { get; set; }
        public double[] TargetPos { get; set; }
        public double[] CenterCircle { get; set; }
        public int ArcDirection { get; set; }
        public int MotionType { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public TwoAxisCircularInterpolationCommandParam(Guid[] guids, int coordinateSystemNo, double[] targetPos, double[] centerCircle, int arcDirection, int motionType, double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            Guids = guids;
            CoordinateSystemNo = coordinateSystemNo;
            TargetPos = targetPos;
            CenterCircle = centerCircle;
            ArcDirection = arcDirection;
            MotionType = motionType;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = decTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class ThreeAxisCircularInterpolationCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] Guids { get; set; }
        public int CoordinateSystemNo { get; set; }
        public double[] TargetPos { get; set; }
        public double[] CenterCircle { get; set; }
        public int ArcDirection { get; set; }
        public int MotionType { get; set; }
        public double StartSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double AccTimeT { get; set; }
        public double DecTimeT { get; set; }
        public double AccTimeS { get; set; }
        public double DecTimeS { get; set; }
        public ThreeAxisCircularInterpolationCommandParam(Guid[] guids, int coordinateSystemNo, double[] targetPos, double[] centerCircle, int arcDirection, int motionType, double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            Guids = guids;
            CoordinateSystemNo = coordinateSystemNo;
            TargetPos = targetPos;
            CenterCircle = centerCircle;
            ArcDirection = arcDirection;
            MotionType = motionType;
            StartSpeed = startSpeed;
            MaxSpeed = maxSpeed;
            AccTimeT = accTimeT;
            DecTimeT = decTimeT;
            AccTimeS = decTimeS;
            DecTimeS = decTimeS;
        }
    }

    public class SetAxisMoveParameterCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public MotionControlArcFeedForwardParameters MotionForwardParamter { get; set; }
        public MotionControlPositionComparison2DParameters Motion2DParamter { get; set; }
        public SetAxisMoveParameterCommandParam(Guid guid, MotionControlArcFeedForwardParameters motionForwardParamter, MotionControlPositionComparison2DParameters motion2DParamter)
        {
            Guid = guid;
            MotionForwardParamter = motionForwardParamter;
            Motion2DParamter = motion2DParamter;
        }
    }

    public class GetInputStateCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int IoChannel { get; set; }
        public GetInputStateCommandParam(int channel)
        {
            IoChannel = channel;
        }
    }
    public class GetOutputStateCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int IoChannel { get; set; }
        public GetOutputStateCommandParam(int ioChannel)
        {
            IoChannel = ioChannel;
        }
    }
    public class GetInOutputStateCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public GetInOutputStateCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }

    public class SetOutputStateCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public bool IsHave { get; set; }
        public SetOutputStateCommandParam(Guid guid, bool isHave)
        {
            Guid = guid;
            IsHave = isHave;
        }
    }

    public class GetInputNumCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int IoChannel { get; set; }
        public GetInputNumCommandParam(int ioChannel)
        {
            IoChannel = ioChannel;
        }
    }
    public class GetOutputNumCommandParam : MotionControl_Cmd_Param_Base
    { 
        public int IoChannel { get; set; }
        public GetOutputNumCommandParam(int ioChannel)
        {
            IoChannel = ioChannel;
        }
    }
    public class GetInOutputNumCommandParam : MotionControl_Cmd_Param_Base
    { 
        public Guid Guid { get; set; }
        public GetInOutputNumCommandParam(Guid guid)
        {
            Guid = guid;
        }
    }

    public class SetInOutputNumCommandParam : MotionControl_Cmd_Param_Base
    {
        public Guid Guid { get; set; }
        public double AnalogValue { get; set; }
        public SetInOutputNumCommandParam(Guid guid, double analogValue)
        {
            Guid = guid;
            AnalogValue = analogValue;
        }
    }
     public class WaitCrdMoveDoneCmdParam : MotionControl_Cmd_Param_Base
    {
        public int CoordinateSystemNo { get; set; }
        public int Timeout { get; set; }
        public WaitCrdMoveDoneCmdParam(int coordinateSystemNo, int timeout)
        {
            CoordinateSystemNo = coordinateSystemNo;
            Timeout = timeout;
        }
    }

    // Response classes for all commands
    public class GetAxisStateCommandResponse : MotionControl_Cmd_Response_Base
    {
        public bool State { get; set; }
        public GetAxisStateCommandResponse(bool state)
        {
            State = state;
        }
    }

    public class AbsoluteMoveCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public AbsoluteMoveCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class RelativeMoveCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public RelativeMoveCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class VelocityMoveCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public VelocityMoveCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class AxisStopCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public AxisStopCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class AxisHomeCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public AxisHomeCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class AxisEnabledCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public AxisEnabledCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class GetAxisPosCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Position { get; set; }
        public GetAxisPosCommandResponse(double position)
        {
            Position = position;
        }
    }

    public class SetAxisPosCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Result { get; set; }
        public SetAxisPosCommandResponse(double result)
        {
            Result = result;
        }
    }

    public class WaitAxisStopCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public WaitAxisStopCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class ClearAxisAlarmCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public ClearAxisAlarmCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class SetAxisSoftLimitCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public SetAxisSoftLimitCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class GetAxisSoftLimitCommandResponse : MotionControl_Cmd_Response_Base
    {
        public MotionControlAxisSoftLimit AxisSoftLimit { get; set; }
        public GetAxisSoftLimitCommandResponse(MotionControlAxisSoftLimit axisSoftLimit)
        {
            AxisSoftLimit = axisSoftLimit;
        }
    }

    public class GetAxisPlanSpeedCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Speed { get; set; }
        public GetAxisPlanSpeedCommandResponse(double speed)
        {
            Speed = speed;
        }
    }

    public class GetAxisActualSpeedCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Speed { get; set; }
        public GetAxisActualSpeedCommandResponse(double speed)
        {
            Speed = speed;
        }
    }

    public class TwoAxisLinearInterpolationCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public TwoAxisLinearInterpolationCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class ThreeAxisLinearInterpolationCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public ThreeAxisLinearInterpolationCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class TwoAxisCircularInterpolationCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public TwoAxisCircularInterpolationCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class ThreeAxisCircularInterpolationCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public ThreeAxisCircularInterpolationCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class SetAxisMoveParameterCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public SetAxisMoveParameterCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class GetInputStateCommandResponse : MotionControl_Cmd_Response_Base
    {
        public bool State { get; set; }
        public GetInputStateCommandResponse(bool state)
        {
            State = state;
        }
    }

    public class GetOutputStateCommandResponse : MotionControl_Cmd_Response_Base
    {
        public bool State { get; set; }
        public GetOutputStateCommandResponse(bool state)
        {
            State = state;
        }
    }

    public class GetInOutputStateCommandResponse : MotionControl_Cmd_Response_Base
    {
        public bool State { get; set; }
        public GetInOutputStateCommandResponse(bool state)
        {
            State = state;
        }
    }

    public class SetOutputStateCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public SetOutputStateCommandResponse(int result)
        {
            Result = result;
        }
    }

    public class GetInputNumCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Value { get; set; }
        public GetInputNumCommandResponse(double value)
        {
            Value = value;
        }
    }

    public class GetOutputNumCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Value { get; set; }
        public GetOutputNumCommandResponse(double value)
        {
            Value = value;
        }
    }

    public class GetInOutputNumCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Value { get; set; }
        public GetInOutputNumCommandResponse(double value)
        {
            Value = value;
        }
    }

    public class SetInOutputNumCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double Result { get; set; }
        public SetInOutputNumCommandResponse(double result)
        {
            Result = result;
        }
    }

    public class WaitCrdMoveDoneCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int Result { get; set; }
        public WaitCrdMoveDoneCommandResponse(int result)
        {
            Result = result;
        }
    }
}
