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
    /// IO 输入读取指令实现
    /// </summary>
    internal class GetIOInput : IOControlCmdBase, IDevControlCmd
    {
        public GetIOInput(Dictionary<Guid, IStateReadWrite> ioInstances) : base(ioInstances)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.GetIOInput;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            GetIOInput_Param getIOInput_Param = RequireParam<GetIOInput_Param>(param, DevControlCmdIDs.GetIOInput);

            return new GetIOInput_Response(GetIO(getIOInput_Param.IOGuid).Read());
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
