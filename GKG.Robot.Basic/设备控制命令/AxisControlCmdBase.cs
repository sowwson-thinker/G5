using GKG.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    /// <summary>
    /// 轴运动控制指令基类
    /// </summary>
    public abstract class AxisControlCmdBase
    {
        protected IMotionControl _motionControl;
        protected Dictionary<Guid, int> _axisBindings;
        public AxisControlCmdBase(IMotionControl motionControl, Dictionary<Guid, int> axisBindings)
        {
            _motionControl = motionControl;
            _axisBindings = axisBindings;
        }
        /// <summary>
        /// 轴锁定通用方法
        /// </summary>
        /// <param name="axisId"></param>
        /// <returns></returns>
        protected Guid LockAxis(Guid axisId)
        {
            if(_axisBindings!=null && _axisBindings.TryGetValue(axisId,out int axisNo))
            {
                LockAxisCommandResult rst = (LockAxisCommandResult)_motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.LockAxis, new LockAxisCommandParam(axisNo, 1000));
                return rst.AxisGuid;
            }
            throw new Exception("无轴绑定参数");
        }

        protected void UnLockAxis(Guid axisGuid)
        {
            _motionControl.ExecCmd(MotionControlCategoryBaseCmdIds.UnLockAxis, new UnLockAxisCommandParam(axisGuid));
        }
    }
}
