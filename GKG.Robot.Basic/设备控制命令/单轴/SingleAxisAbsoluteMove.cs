using GKG.ElectronicControl;
using GKG.Maths;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Numerics;

namespace GKG.Robot
{

    /// <summary>
    /// 单轴绝对运动指令实现
    /// </summary>
    internal class SingleAxisAbsoluteMove : AxisControlCmdBase, IDevControlCmd
    {
        public SingleAxisAbsoluteMove(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {

        }
        string IDevControlCmd.CmdID => DevControlCmdIDs.SingleAxisAbsoluteMove;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => true;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is SingleAxisAbsoluteMove_Param absoluteMove_Param)
            {
                Guid axisGuid = Guid.Empty;
                try
                {
                    // 轴锁定
                    axisGuid = LockAxis(absoluteMove_Param.CommandParam.LogicAxis);
                    // 逻辑轴Guid转换成轴绑定Guid
                    double speed = absoluteMove_Param.CommandParam.Speed;
                    double position = absoluteMove_Param.CommandParam.TargetPosition;
                    double accTime = absoluteMove_Param.CommandParam.Acceleration > 0 ? speed / absoluteMove_Param.CommandParam.Acceleration : 0.1;
                    AbsoluteMoveCommandParam absoluteMoveCommandParam = new AbsoluteMoveCommandParam(axisGuid, 0, position, 0, speed, accTime, accTime, accTime, accTime);
                    AbsoluteMoveCommandResponse absoluteMoveCommandResponse = (AbsoluteMoveCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.AbsoluteMove, absoluteMoveCommandParam);
                    _motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.WaitAxisStop, new WaitAxisStopCommandParam(axisGuid,60000));
                    // 执行绝对运动并返回结果
                    return new SingleAxisAbsoluteMove_Response(absoluteMoveCommandResponse);
                }
                finally
                {
                    if (axisGuid != Guid.Empty)
                    {
                        UnLockAxis(axisGuid);
                    }
                }

            }
            return null!;
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is SingleAxisAbsoluteMove_Param absoluteMove_Param)
            {
                double currentPos = ((GetAxisPosCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.GetAxisPos, new GetAxisPosByAxisCommandParam(_axisBindings[absoluteMove_Param.CommandParam.LogicAxis], MotionControlAxisPositionType.Command))).Position;
                double targetPos = absoluteMove_Param.CommandParam.TargetPosition;
                List<double[]> points = GKGMath.CalculateEquallySpacedPoints(new double[] { currentPos }, new double[] { targetPos }, 0.1);
                List<List<LogicAxisesConstantValues>> traj = new List<List<LogicAxisesConstantValues>>();
                Guid axisGuid = absoluteMove_Param.CommandParam.LogicAxis;
                foreach (var point in points)
                {
                    List<LogicAxisesConstantValues> axisPosition = new List<LogicAxisesConstantValues>();
                    foreach (var positionValue in point)
                    {
                        axisPosition.Add(new LogicAxisesConstantValues
                        {
                            Axis = axisGuid,
                            PositionValue = positionValue,
                        });
                    }
                    traj.Add(axisPosition);
                }
                return traj;
            }
            throw new NotImplementedException("参数不正确");
        }
    }
}
