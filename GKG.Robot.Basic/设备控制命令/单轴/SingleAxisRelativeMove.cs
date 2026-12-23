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
    /// 单轴相对运动指令实现
    /// </summary>
    internal class SingleAxisRelativeMove : AxisControlCmdBase, IDevControlCmd
    {
        public SingleAxisRelativeMove(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {

        }
        string IDevControlCmd.CmdID => DevControlCmdIDs.SingleAxisRelativeMove;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => true;

        /// <summary>
        /// 指令执行
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is SingleAxisRelativeMove_Param relativeMove_Param)
            {
                Guid axisGuid = Guid.Empty;
                try
                {
                    // 轴锁定
                    axisGuid = LockAxis(relativeMove_Param.CommandParam.LogicAxis);
                    // 逻辑轴Guid转换成轴绑定Guid
                    double speed = relativeMove_Param.CommandParam.Speed;
                    double distance = relativeMove_Param.CommandParam.Distance;
                    double accTime = relativeMove_Param.CommandParam.Acceleration > 0 ? speed / relativeMove_Param.CommandParam.Acceleration : 0.1;
                    RelativeMoveCommandParam relativeMoveCommandParam = new RelativeMoveCommandParam(axisGuid, 0, distance, 0, speed, accTime, accTime, accTime, accTime);
                    // 执行相对运动并返回结果
                    RelativeMoveCommandResponse relativeMoveCommandResponse = (RelativeMoveCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.RelativeMove, relativeMoveCommandParam);
                    _motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.WaitAxisStop, new WaitAxisStopCommandParam(axisGuid, 60000));
                    return new SingleAxisRelativeMove_Response(relativeMoveCommandResponse);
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
