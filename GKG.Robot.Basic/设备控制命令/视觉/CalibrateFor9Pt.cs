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
    internal class CalibrateFor9Pt : VisionControlCmdBase, IDevControlCmd
    {
        public CalibrateFor9Pt(IVisionDriver vision) : base(vision)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.CalibrateFor9Pt;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (param != null && param is CalibrateFor9Pt_Param calibrateFor9PtParam)
            {
                return new CalibrateFor9Pt_Response((CalibrateFor9PtRespose)_vision.ExecCmd(VisionCmdIDs.CalibrateFor9Pt, calibrateFor9PtParam.CommandParam));
            }
            throw new Exception("执行CalibrateFor9Pt指令但无CalibrateFor9Pt参数");
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
