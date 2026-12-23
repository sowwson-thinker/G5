using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Numerics;

namespace GKG.Robot
{

    /// <summary>
    /// 2D位置比较输出
    /// </summary>
    internal class PositionComparison2D : AxisControlCmdBase, IDevControlCmd
    {
        public PositionComparison2D(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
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
            if (_motionControl != null && param != null && param is PositionComparison2D_Param positionComparison2D_Param)
            {
                List<Guid> lockedAxisGuids = new List<Guid>();
                try
                {
                    // 轴锁定并将逻辑轴Guid转换成轴绑定Guid
                    Guid[] axisGuids = new Guid[positionComparison2D_Param.CommandParam.AxisGuidList.Length];
                    for (int i = 0; i < positionComparison2D_Param.CommandParam.AxisGuidList.Length; i++)
                    {
                        axisGuids[i] = LockAxis(positionComparison2D_Param.CommandParam.AxisGuidList[i]);
                        //positionComparison2D_Param.CommandParam.AxisGuidList[i] = axisGuids[i];
                        lockedAxisGuids.Add(axisGuids[i]);
                    }
                    PositionComparison2DCmdParam positionComparison2DCmdParam = new PositionComparison2DCmdParam(
                        positionComparison2D_Param.CommandParam.CoordinateSystemNo,
                        lockedAxisGuids.ToArray(),
                        positionComparison2D_Param.CommandParam.PositionComparisonTriggerPoints,
                        positionComparison2D_Param.CommandParam.MotionTrajectoryList
                        );
                    // 执行绝对运动并返回结果
                    return new PositionComparison2D_Response((PositionComparison2DCommandResponse)_motionControl.ExecCmd(MotionControlCategoryACmdIds.PositionComparison2D, positionComparison2DCmdParam));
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
