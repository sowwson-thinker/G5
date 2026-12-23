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
    internal class CoordinateTransform : VisionControlCmdBase, IDevControlCmd
    {
        public CoordinateTransform(IVisionDriver vision) : base(vision)
        {

        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.CoordinateTransform;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (param != null && param is CoordinateTransform_Param coordinateTransformParam)
            {
                return new CoordinateTransform_Response((CoordinateTransformResponse)_vision.ExecCmd(VisionCmdIDs.CoordinateTransform, coordinateTransformParam.CommandParam));
            }
            throw new Exception("执行CoordinateTransform指令但无CoordinateTransform参数");
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
