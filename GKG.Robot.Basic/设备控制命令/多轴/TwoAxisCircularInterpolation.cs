using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Numerics;

namespace GKG.Robot
{

    /// <summary>
    /// 二轴圆弧插补指令实现
    /// </summary>
    internal class TwoAxisCircularInterpolation : AxisControlCmdBase, IDevControlCmd
    {
        public TwoAxisCircularInterpolation(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.TwoAxisCircularInterpolation;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => true;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is TwoAxisCircularInterpolation_Param interpolationParam)
            {
                List<Guid> lockedAxisGuids = new List<Guid>();
                try
                {
                    // 轴锁定并将逻辑轴Guid转换成轴绑定Guid
                    Guid[] axisGuids = new Guid[interpolationParam.CommandParam.AxisGuids.Length];
                    for (int i = 0; i < interpolationParam.CommandParam.AxisGuids.Length; i++)
                    {
                        axisGuids[i] = LockAxis(interpolationParam.CommandParam.AxisGuids[i]);
                        lockedAxisGuids.Add(axisGuids[i]);
                    }
                    double speed = interpolationParam.CommandParam.Speed;
                    double accTime = interpolationParam.CommandParam.Acceleration > 0 ? speed / interpolationParam.CommandParam.Acceleration : 0.1;
                    TwoAxisCircularInterpolationCommandParam twoAxisCircularInterpolationCommandParam = new TwoAxisCircularInterpolationCommandParam(axisGuids, interpolationParam.CommandParam.CoordinateSystemNo, interpolationParam.CommandParam.TargetPosition,
                        interpolationParam.CommandParam.CenterPosition, interpolationParam.CommandParam.ArcDirection, 0, 0, speed, accTime, accTime, accTime, accTime);
                    // 执行二轴圆弧插补并返回结果
                    TwoAxisCircularInterpolationCommandResponse twoAxisCircularInterpolationCommandResponse = (TwoAxisCircularInterpolationCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.TwoAxisCircularInterpolation, twoAxisCircularInterpolationCommandParam);
                    _motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.WaitCrdMoveDone, new WaitCrdMoveDoneCmdParam(0, 60000));

                    return new TwoAxisCircularInterpolation_Response(twoAxisCircularInterpolationCommandResponse);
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
