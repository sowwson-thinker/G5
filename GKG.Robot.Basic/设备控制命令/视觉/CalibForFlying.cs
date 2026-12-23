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
    internal class CalibForFlying : VisionControlCmdBase, IDevControlCmd
    {
        public CalibForFlying(IVisionDriver vision) : base(vision)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.CalibForFlying;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (param != null && param is CalibForFlying_Param calibForFlyingParam)
            {
                _vision.ExecCmd(VisionCmdIDs.CalibForFlying, calibForFlyingParam.CommandParam);
                return new CalibForFlying_Response();
            }
            throw new Exception("执行CalibForFlying指令但无CalibForFlying参数");
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
