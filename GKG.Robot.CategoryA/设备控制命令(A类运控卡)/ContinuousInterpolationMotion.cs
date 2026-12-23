using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Numerics;

namespace GKG.Robot
{

    /// <summary>
    /// 连续插补
    /// </summary>
    internal class ContinuousInterpolationMotion : AxisControlCmdBase, IDevControlCmd
    {
        public ContinuousInterpolationMotion(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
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
            if (_motionControl != null && param != null && param is ContinuousInterpolationMotion_Param continuousInterpolationMotion_Param)
            {
                List<Guid> lockedAxisGuids = new List<Guid>();
                try
                {
                    // 轴锁定并将逻辑轴Guid转换成轴绑定Guid
                    Guid[] axisGuids = new Guid[continuousInterpolationMotion_Param.CommandParam.AxisGuidList.Length];
                    for (int i = 0; i < continuousInterpolationMotion_Param.CommandParam.AxisGuidList.Length; i++)
                    {
                        axisGuids[i] = LockAxis(continuousInterpolationMotion_Param.CommandParam.AxisGuidList[i]);
                        //continuousInterpolationMotion_Param.CommandParam.AxisGuidList[i] = axisGuids[i];
                        lockedAxisGuids.Add(axisGuids[i]);
                    }
                    ContinuousInterpolationMotionCmdParam continuousInterpolationMotionCmdParam = new ContinuousInterpolationMotionCmdParam(
                        continuousInterpolationMotion_Param.CommandParam.CoordinateSystemNo, 
                        lockedAxisGuids.ToArray(), 
                        continuousInterpolationMotion_Param.CommandParam.MotionTrajectoryList);
                    // 执行绝对运动并返回结果
                    return new ContinuousInterpolationMotion_Response((ContinuousInterpolationMotionCommandResponse)_motionControl.ExecCmd(MotionControlCategoryACmdIds.ContinuousInterpolationMotion, continuousInterpolationMotionCmdParam));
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
