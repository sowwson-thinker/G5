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
    internal class GetFlyingRst : VisionControlCmdBase, IDevControlCmd
    {
        public GetFlyingRst(IVisionDriver vision) : base(vision)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.GetFlyingRst;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            return new GetFlyingRst_Response((FlyingRst)_vision.ExecCmd(VisionCmdIDs.GetFlyingRst, null!));
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
