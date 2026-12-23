using GKG.ElectronicControl;
using GKG.Vision;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.Vision;
using System;
using System.Numerics;

namespace GKG.Robot
{
    internal class SetIOInstance : VisionControlCmdBase, IDevControlCmd
    {
        public SetIOInstance(IVisionDriver vision) : base(vision)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.SetIOInstance;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (param != null && param is SetIOInstance_Param setIOInstanceParam)
            {
                _vision.ExecCmd(VisionCmdIDs.SetIOInstance, setIOInstanceParam.CommandParam);
                return new SetIOInstance_Response();
            }
            throw new Exception("执行SetIOInstance指令但无SetIOInstance参数");
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
