using System;
using Griffins.ImeIOT;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// 双控单限位气缸。
    /// IO 点位顺序：伸出控制、缩回控制、限位（伸出到位信号）。
    /// </summary>
    public class DualActSingleLimCy : CylinderBaseClass
    {
        /// <summary>
        /// 伸出控制 IO 点位
        /// </summary>
        private readonly Guid onControlIOGuid;

        /// <summary>
        /// 缩回控制 IO 点位
        /// </summary>
        private readonly Guid offControlIOGuid;

        /// <summary>
        /// 限位 IO 点位（伸出到位信号）
        /// </summary>
        private readonly Guid limitIOGuid;

        /// <summary>
        /// 创建双控单限位气缸
        /// </summary>
        /// <param name="subMMAlias">子机械模组别名</param>
        /// <param name="ioGuids">IO 点位 GUID：伸出控制、缩回控制、限位（限位可传空，表示不检测到位）</param>
        public DualActSingleLimCy(SubMMAlias subMMAlias, IEnumerable<Guid> ioGuids) : base(subMMAlias, ioGuids, 3, 2)
        {
            onControlIOGuid = IOGuids[0];
            offControlIOGuid = IOGuids[1];
            limitIOGuid = IOGuids[2];
        }

        /// <summary>
        /// 气缸伸出：伸出到位后限位应为有效电平
        /// </summary>
        /// <returns>是否在超时前到达伸出位</returns>
        public override bool Stretch()
        {
            WriteIO(onControlIOGuid, true);
            WriteIO(offControlIOGuid, false);
            PulseControlCoils(onControlIOGuid, offControlIOGuid);

            if (WaitIO(limitIOGuid, InPosLevel, CylinderDelay))
            {
                base.OnStretchFinished();
                return true;
            }

            return false;
        }

        /// <summary>
        /// 气缸缩回：缩回到位后限位应回到无效电平
        /// </summary>
        /// <returns>是否在超时前到达缩回位</returns>
        public override bool Retract()
        {
            WriteIO(onControlIOGuid, false);
            WriteIO(offControlIOGuid, true);
            PulseControlCoils(offControlIOGuid, onControlIOGuid);

            if (WaitIO(limitIOGuid, !InPosLevel, CylinderDelay))
            {
                base.OnRetractFinished();
                return true;
            }

            return false;
        }

        protected override ECylinderPosType _GetCylinderPosType()
        {
            if (ReadIO(limitIOGuid) == InPosLevel)
            {
                return ECylinderPosType.Stretch;
            }

            return ECylinderPosType.Retract;
        }
    }
}
