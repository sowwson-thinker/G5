using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{

    /// <summary>
    /// 单轴连续运动指令实现
    /// </summary>
    internal class SingleAxisVelocityMove : AxisControlCmdBase, IDevControlCmd
    {
        string IDevControlCmd.CmdID => DevControlCmdIDs.SingleAxisVelocityMove;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;
        public SingleAxisVelocityMove(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {

        }
        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is SingleAxisVelocityMove_Param velocityMov_Param)
            {
                Guid axisGuid = Guid.Empty;
                try
                {
                    // 轴锁定
                    axisGuid = LockAxis(velocityMov_Param.CommandParam.LogicAxis);
                    // 逻辑轴Guid转换成轴绑定Guid
                    double speed = velocityMov_Param.CommandParam.Speed;
                    double accTime = velocityMov_Param.CommandParam.Acceleration > 0 ? Math.Abs(speed) / velocityMov_Param.CommandParam.Acceleration : 0.1;

                    // 执行连续运动并返回结果
                    VelocityMoveCommandParam velocityMoveCommandParam = new VelocityMoveCommandParam(axisGuid, 0, 0,speed, accTime, accTime, accTime, accTime);
                    return new SingleAxisVelocityMove_Response((VelocityMoveCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.VelocityMove, velocityMoveCommandParam));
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
            return null!;
        }
    }
}
