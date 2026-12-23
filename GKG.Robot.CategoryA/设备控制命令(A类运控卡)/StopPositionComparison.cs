using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Numerics;

namespace GKG.Robot
{

    /// <summary>
    /// 手动位置比较输出
    /// </summary>
    internal class StopPositionComparison : AxisControlCmdBase, IDevControlCmd
    {
        public StopPositionComparison(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {
        }

        string IDevControlCmd.CmdID => DevControlCategoryACmdIDs.ContinuousInterpolationMotion;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => true;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is StopPositionComparison_Param stopManualPositionComparison_Param)
            {
                try
                {
                    // 执行绝对运动并返回结果
                    return new StopPositionComparison_Response((StopManualPositionComparisonCommandResponse)_motionControl.ExecCmd(MotionControlCategoryACmdIds.StopManualPositionComparison, stopManualPositionComparison_Param.CommandParam));
                }
                finally
                {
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
