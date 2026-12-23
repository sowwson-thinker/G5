using GKG.Activity.General;
using GKG.MotionControl;
using GKG.Robot;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.DevActivityCmd.General
{
    public static class MotionHelper
    {
        public static void MoveTo(IDevControlActivityHost activityHost, LogicAxisesConstantValues[] position, NonProcessingTrajectoryParameters motionParam)
        {
            if (position != null)
            {
                switch (position.Length)
                {
                    case 1:
                        {
                            // 单轴移动
                            activityHost.ExecCmd(DevControlCmdIDs.SingleAxisAbsoluteMove, new SingleAxisAbsoluteMove_Param()
                            {
                                CommandParam = new AbsoluteMoveInstruction
                                {
                                    LogicAxis = position[0].Axis,
                                    TargetPosition = position[0].PositionValue,
                                    Acceleration = motionParam.Acceleration,
                                    Speed = motionParam.MaxSpeed,
                                }
                            }, 60000);
                        }
                        break;
                    case 2:
                        {
                            // 2轴插补
                            double[] targetPosition = new double[2];
                            targetPosition[0] = position[0].PositionValue;
                            targetPosition[1] = position[1].PositionValue;
                            Guid[] axisGuids = new Guid[2];
                            axisGuids[0] = position[0].Axis;
                            axisGuids[1] = position[1].Axis;
                            activityHost.ExecCmd(DevControlCmdIDs.TwoAxisLinearInterpolation, new TwoAxisLinearInterpolation_Param()
                            {
                                CommandParam = new TwoAxisLinearInterpolationParam
                                {
                                    CoordinateSystemNo = 0,
                                    AxisGuids = axisGuids,
                                    TargetPosition = targetPosition,
                                    Acceleration = motionParam.Acceleration,
                                    Speed = motionParam.MaxSpeed,
                                }
                            }, 60000);
                        }
                        break;
                    case 3:
                        {
                            // 3轴插补
                            double[] targetPosition = new double[3];
                            targetPosition[0] = position[0].PositionValue;
                            targetPosition[1] = position[1].PositionValue;
                            targetPosition[2] = position[2].PositionValue;
                            Guid[] axisGuids = new Guid[3];
                            axisGuids[0] = position[0].Axis;
                            axisGuids[1] = position[1].Axis;
                            axisGuids[2] = position[2].Axis;
                            activityHost.ExecCmd(DevControlCmdIDs.ThreeAxisLinearInterpolation, new ThreeAxisLinearInterpolation_Param()
                            {
                                CommandParam = new ThreeAxisLinearInterpolationParam
                                {
                                    CoordinateSystemNo = 0,
                                    AxisGuids = axisGuids,
                                    TargetPosition = targetPosition,
                                    Acceleration = motionParam.Acceleration,
                                    Speed = motionParam.MaxSpeed,
                                }
                            }, 60000);
                        }
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
