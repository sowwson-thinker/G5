using GKG.MotionControl;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.MotionCalc;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.ElectronicControl
{
    public static class MotionControlCategoryACmdIds
    {
        public const string OnlineSpeedChange = nameof(OnlineSpeedChange);
        public const string OnlineTargetPositionChange = nameof(OnlineTargetPositionChange);
        public const string Set2DCompensationParameters = nameof(Set2DCompensationParameters);
        public const string Set2DCompensationEnabled = nameof(Set2DCompensationEnabled);
        public const string Get2DCompensationParameters = nameof(Get2DCompensationParameters);
        public const string GetAbsoluteMotionPlanningTimeCmd = nameof(GetAbsoluteMotionPlanningTimeCmd);
        public const string SetPositionLatch = nameof(SetPositionLatch);
        public const string SetPositionLatchEnabled = nameof(SetPositionLatchEnabled);
        public const string GetPositionLatchResult = nameof(GetPositionLatchResult);
        public const string ContinuousInterpolationMotion = nameof(ContinuousInterpolationMotion);
        public const string PositionComparison2D = nameof(PositionComparison2D);
        public const string ManualPositionComparison = nameof(ManualPositionComparison);
        public const string StopManualPositionComparison = nameof(StopManualPositionComparison);
    }
    public class OnlineSpeedChangeCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid AxisGuid { get; set; }
        public double TargetSpeed { get; set; }
        public OnlineSpeedChangeCmdParam(Guid axisGuid, double targetSpeed)
        {
            AxisGuid = axisGuid;
            TargetSpeed = targetSpeed;
        }
    }

    public class OnlineTargetPositionChangeCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid AxisGuid { get; set; }
        public double TargetPosition { get; set; }
        public OnlineTargetPositionChangeCmdParam(Guid axisGuid, double targetPosition)
        {
            AxisGuid = axisGuid;
            TargetPosition = targetPosition;
        }
    }

    public class Set2DCompensationParametersCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] AxisGuidList { get; set; }
        public MotionControl2DOffsetParameters CompensationParams { get; set; }
        public Set2DCompensationParametersCmdParam(Guid[] axisGuidList, MotionControl2DOffsetParameters compensationParams)
        {
            AxisGuidList = axisGuidList;
            CompensationParams = compensationParams;
        }
    }

    public class Set2DCompensationEnabledCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] AxisGuidList { get; set; }
        public int CompensationCoordinateSystemId { get; set; }
        public bool IsEnabled { get; set; }
        public Set2DCompensationEnabledCmdParam(Guid[] axisGuidList, int compensationCoordinateSystemId, bool isEnabled)
        {
            AxisGuidList = axisGuidList;
            CompensationCoordinateSystemId = compensationCoordinateSystemId;
            IsEnabled = isEnabled;
        }
    }

    public class Get2DCompensationParametersCmdParam : MotionControl_Cmd_Param_Base
    {
        public int[] AxisList { get; set; }
        public int CoordinateSystemId { get; set; }
        public Point2D Point { get; set; }
        public Get2DCompensationParametersCmdParam(int[] axisList, int coordinateSystemId, Point2D point)
        {
            AxisList = axisList;
            CoordinateSystemId = coordinateSystemId;
            Point = point;
        }
    }

    public class GetAbsoluteMotionPlanningTimeCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid AxisGuid {  get; set; }
        public GetAbsoluteMotionPlanningTimeCmdParam(Guid axisGuid)
        {
            AxisGuid = axisGuid;
        }
    }

    public class GetAbsoluteMotionPlanningTimeByAxisCmdParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get; set; }
        public GetAbsoluteMotionPlanningTimeByAxisCmdParam(int axis)
        {
            Axis = axis;
        }
    }

    public class SetPositionLatchCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid AxisGuid { get; set; }
        public MotionControlPositionLatchCaptureLogic PositionLatchCaptureLogic { get; set; }
        public int Channel { get; set; }
        public MotionControlPositionLatchSignalTriggerMode PositionLatchSignalTriggerMode { get; set; }
        public short Level { get; set; }
        public int TriggerCount { get; set; }
        public SetPositionLatchCmdParam(Guid axisGuid, MotionControlPositionLatchCaptureLogic positionLatchCaptureLogic, int channel, MotionControlPositionLatchSignalTriggerMode positionLatchSignalTriggerMode, short level, int triggerCount)
        {
            AxisGuid = axisGuid;
            PositionLatchCaptureLogic = positionLatchCaptureLogic;
            Channel = channel;
            PositionLatchSignalTriggerMode = positionLatchSignalTriggerMode;
            Level = level;
            TriggerCount = triggerCount;
        }
    }

    public class SetPositionLatchEnabledCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid AxisGuid { get; set; }
        public bool IsEnabled { get; set; }
        public SetPositionLatchEnabledCmdParam(Guid axisGuid, bool enabled)
        {
            AxisGuid = axisGuid;
            IsEnabled = enabled;
        }
    }

    public class GetPositionLatchResultByGuidCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid AxisGuid { get; set; }
        public GetPositionLatchResultByGuidCmdParam(Guid axisGuid)
        {
            AxisGuid = axisGuid;
        }
    }

    public class GetPositionLatchResultByAxisCmdParam : MotionControl_Cmd_Param_Base
    {
        public int Axis { get; set; }
        public GetPositionLatchResultByAxisCmdParam(int axis)
        {
            Axis = axis;
        }
    }

    public class ContinuousInterpolationMotionCmdParam : MotionControl_Cmd_Param_Base
    {
        public int CoordinateSystemNo { get; set; }
        public Guid[] AxisGuidList { get; set; }
        public MotionInstructionBase[] MotionTrajectoryList {  get; set; }
        public ContinuousInterpolationMotionCmdParam(int coordinateSystemNo, Guid[] axisGuidList, MotionInstructionBase[] motionTrajectoryList)
        {
            CoordinateSystemNo = coordinateSystemNo;
            AxisGuidList = axisGuidList;
            MotionTrajectoryList = motionTrajectoryList;
        }
    }

    public class PositionComparison2DCmdParam : MotionControl_Cmd_Param_Base
    {
        public int CoordinateSystemNo { get; set; }
        public Guid[] AxisGuidList { get; set; }
        public MotionControlPositionComparisonTriggerPoint[] PositionComparisonTriggerPoints { get; set; }
        public MotionInstructionBase[] MotionTrajectoryList { get; set; }
        public PositionComparison2DCmdParam(int coordinateSystemNo, Guid[] axisGuidList, MotionControlPositionComparisonTriggerPoint[] positionComparisonTriggerPoints, MotionInstructionBase[] motionTrajectoryList)
        {
            CoordinateSystemNo = CoordinateSystemNo;
            AxisGuidList = axisGuidList;
            PositionComparisonTriggerPoints = positionComparisonTriggerPoints;
            MotionTrajectoryList = motionTrajectoryList;
        }
    }

    public class ManualPositionComparisonCmdParam : MotionControl_Cmd_Param_Base
    {
        public Guid[] AxisGuidList { get; set; }
        public int[] Channel { get; set; }
        
        public short StartLevel { get; set; }
        
        public int PulseOutputMode { get; set; }
        public int TriggerCount { get; set; }
        public double OpenTime { get; set; }
        public double CloseTime { get; set; }
        public ManualPositionComparisonCmdParam(Guid[] axisGuidList, int[] channel, short startLevel, int pulseOutputMode, int triggerCount, double openTime, double closeTime)
        {
            AxisGuidList = axisGuidList;
            Channel = channel;
            StartLevel = startLevel;
            PulseOutputMode = pulseOutputMode;
            TriggerCount = triggerCount;
            OpenTime = openTime;
            CloseTime = closeTime;
        }
    }
    public class StopManualPositionComparisonCmdParam : MotionControl_Cmd_Param_Base
    {

    }

    // Response classes for CategoryA commands
    public class OnlineSpeedChangeCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class OnlineTargetPositionChangeCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class Set2DCompensationParametersCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class Set2DCompensationEnabledCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class Get2DCompensationParametersCommandResponse : MotionControl_Cmd_Response_Base
    {
        public Struct2DOffsetParameters Result { get; set; }
        public Get2DCompensationParametersCommandResponse(Struct2DOffsetParameters result)
        {
            Result = result;
        }
    }

    public class GetAbsoluteMotionPlanningTimeCommandResponse : MotionControl_Cmd_Response_Base
    {
        public int PlanningTime { get; set; }
        public GetAbsoluteMotionPlanningTimeCommandResponse(int planningTime)
        {
            PlanningTime = planningTime;
        }
    }

    public class SetPositionLatchCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class SetPositionLatchEnabledCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class GetPositionLatchResultCommandResponse : MotionControl_Cmd_Response_Base
    {
        public double[] LatchResults { get; set; }
        public GetPositionLatchResultCommandResponse(double[] latchResults)
        {
            LatchResults = latchResults;
        }
    }

    public class ContinuousInterpolationMotionCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class PositionComparison2DCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class ManualPositionComparisonCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }

    public class StopManualPositionComparisonCommandResponse : MotionControl_Cmd_Response_Base
    {
        // void method, empty response for consistency
    }
}
