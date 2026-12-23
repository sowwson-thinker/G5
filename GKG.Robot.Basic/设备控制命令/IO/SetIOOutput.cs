using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using System;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// IO 输出置位指令实现
    /// </summary>
    internal class SetIOOutput : IOControlCmdBase, IDevControlCmd
    {
        public SetIOOutput(Dictionary<Guid, IStateReadWrite> ioInstances) : base(ioInstances)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.SetIOOutput;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            SetIOOutput_Param setIOOutput_Param = RequireParam<SetIOOutput_Param>(param, DevControlCmdIDs.SetIOOutput);

            GetIO(setIOOutput_Param.IOGuid).Write(setIOOutput_Param.Level);
            return new SetIOOutput_Response();
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
