using GKG.ElectronicControl;
using GKG.MotionControl;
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
    /// 单轴停止指令实现
    /// </summary>
    internal class SingleAxisStop : AxisControlCmdBase, IDevControlCmd
    {
        public SingleAxisStop(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.SingleAxisStop;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is SingleAxisStop_Param axisStop_Param)
            {
                Guid axisGuid = Guid.Empty;
                try
                {
                    // 轴锁定
                    _axisBindings.TryGetValue(axisStop_Param.CommandParam.LogicAxis, out int axisNo);
                    // 逻辑轴Guid转换成轴绑定Guid
                    AxisStopByNoCommandParam axisStopByNoCommandParam = new AxisStopByNoCommandParam(axisNo, axisStop_Param.CommandParam.MotionControlAxisStopType);
                    // 执行停止并返回结果
                    return new SingleAxisStop_Response((AxisStopCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.AxisStop, axisStopByNoCommandParam));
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
