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
    internal class ManualPositionComparison : AxisControlCmdBase, IDevControlCmd
    {
        public ManualPositionComparison(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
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
            if (_motionControl != null && param != null && param is ManualPositionComparison_Param manualPositionComparison_Param)
            {
                List<Guid> lockedAxisGuids = new List<Guid>();
                try
                {
                    // 轴锁定并将逻辑轴Guid转换成轴绑定Guid
                    Guid[] axisGuids = new Guid[manualPositionComparison_Param.CommandParam.AxisGuidList.Length];
                    for (int i = 0; i < manualPositionComparison_Param.CommandParam.AxisGuidList.Length; i++)
                    {
                        axisGuids[i] = LockAxis(manualPositionComparison_Param.CommandParam.AxisGuidList[i]);
                        //manualPositionComparison_Param.CommandParam.AxisGuidList[i] = axisGuids[i];
                        lockedAxisGuids.Add(axisGuids[i]);
                    }
                    ManualPositionComparisonCmdParam manualPositionComparisonCmdParam = new ManualPositionComparisonCmdParam(
                        lockedAxisGuids.ToArray(),
                        manualPositionComparison_Param.CommandParam.Channel,
                        manualPositionComparison_Param.CommandParam.StartLevel,
                        manualPositionComparison_Param.CommandParam.PulseOutputMode,
                        manualPositionComparison_Param.CommandParam.TriggerCount,
                        manualPositionComparison_Param.CommandParam.OpenTime,
                        manualPositionComparison_Param.CommandParam.CloseTime
                        );

                    // 执行绝对运动并返回结果
                    return new ManualPositionComparison_Response((ManualPositionComparisonCommandResponse)_motionControl.ExecCmd(MotionControlCategoryACmdIds.ManualPositionComparison, manualPositionComparisonCmdParam));
                }
                finally
                {
                    foreach (var axisGuid in lockedAxisGuids)
                    {
                        if (axisGuid != Guid.Empty)
                        {
                            UnLockAxis(axisGuid);
                        }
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
