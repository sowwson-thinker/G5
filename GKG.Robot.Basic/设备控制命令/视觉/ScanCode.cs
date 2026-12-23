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
    internal class ScanCode : VisionControlCmdBase, IDevControlCmd
    {
        public ScanCode(IVisionDriver vision) : base(vision)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.ScanCode;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (param != null && param is ScanCode_Param scanCodeParam)
            {
                return new ScanCode_Response((ScanCodeResult)_vision.ExecCmd(VisionCmdIDs.ScanCode, scanCodeParam.CommandParam));
            }
            throw new Exception("执行ScanCode指令但无ScanCode参数");
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
