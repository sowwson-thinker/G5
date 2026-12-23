using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Numerics;

namespace GKG.Robot
{

    /// <summary>
    /// 三轴圆弧插补指令实现
    /// </summary>
    internal class ThreeAxisCircularInterpolation : AxisControlCmdBase, IDevControlCmd
    {
        public ThreeAxisCircularInterpolation(IMotionControl motionControl, Dictionary<Guid, int> axisBindings) : base(motionControl, axisBindings)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.ThreeAxisCircularInterpolation;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => true;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (_motionControl != null && param != null && param is ThreeAxisCircularInterpolation_Param interpolationParam)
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
                    ThreeAxisCircularInterpolationCommandParam threeAxisCircularInterpolationCommandParam = new ThreeAxisCircularInterpolationCommandParam(axisGuids, interpolationParam.CommandParam.CoordinateSystemNo, interpolationParam.CommandParam.TargetPosition,
                        interpolationParam.CommandParam.CenterPosition, interpolationParam.CommandParam.ArcDirection, 0, 0, speed, accTime, accTime, accTime, accTime);
                    // 执行三轴圆弧插补并返回结果
                    ThreeAxisCircularInterpolationCommandResponse threeAxisCircularInterpolationCommandResponse = (ThreeAxisCircularInterpolationCommandResponse)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.ThreeAxisCircularInterpolation, threeAxisCircularInterpolationCommandParam);
                    _motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.WaitCrdMoveDone, new WaitCrdMoveDoneCmdParam(0, 60000));
                    return new ThreeAxisCircularInterpolation_Response(threeAxisCircularInterpolationCommandResponse);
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
