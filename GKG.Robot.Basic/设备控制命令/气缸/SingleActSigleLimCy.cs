using System;
using Griffins.ImeIOT;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// 单控单限位气缸。
    /// IO 点位顺序：控制、限位（伸出到位信号）。
    /// </summary>
    public class SingleActSigleLimCy : CylinderBaseClass
    {
        /// <summary>
        /// 控制 IO 点位
        /// </summary>
        private readonly Guid controlIOGuid;

        /// <summary>
        /// 限位 IO 点位（伸出到位信号）
        /// </summary>
        private readonly Guid limitIOGuid;

        /// <summary>
        /// 创建单控单限位气缸
        /// </summary>
        /// <param name="subMMAlias">子机械模组别名</param>
        /// <param name="ioGuids">IO 点位 GUID：控制、限位（限位可传空，表示不检测到位）</param>
        public SingleActSigleLimCy(SubMMAlias subMMAlias, IEnumerable<Guid> ioGuids) : base(subMMAlias, ioGuids, 2, 1)
        {
            controlIOGuid = IOGuids[0];
            limitIOGuid = IOGuids[1];
        }

        /// <summary>
        /// 气缸伸出：伸出到位后限位应为有效电平
        /// </summary>
        /// <returns>是否在超时前到达伸出位</returns>
        public override bool Stretch()
        {
            WriteIO(controlIOGuid, true);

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
            WriteIO(controlIOGuid, false);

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
