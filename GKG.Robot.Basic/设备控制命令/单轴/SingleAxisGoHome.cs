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
    /// 单轴回零指令实现
    /// </summary>
    internal class SingleAxisGoHome : AxisControlCmdBase, IDevControlCmd
    {
        public SingleAxisGoHome(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.SingleAxisGoHome;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is SingleAxisGoHome_Param singleAxisGoHome_Param)
            {
                Guid axisGuid = Guid.Empty;
                try
                {
                    axisGuid = LockAxis(singleAxisGoHome_Param.AxisGuid);
                    AxisHomeCommandParam axisHomeCommandParam = new AxisHomeCommandParam(axisGuid);
                    AxisHomeCommandResponse axisHomeCommandResponse = (AxisHomeCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.AxisHome, axisHomeCommandParam);
                    _motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.WaitAxisStop, new WaitAxisStopCommandParam(axisGuid, 60000));

                    return new SingleAxisGoHome_Response(axisHomeCommandResponse);
                }
                finally
                {
                    if(axisGuid != Guid.Empty)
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
