using System;
using Griffins.ImeIOT;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// 单控双限位气缸。
    /// IO 点位顺序：控制、伸出到位、缩回到位。
    /// </summary>
    public class SingleActDualLimCy : CylinderBaseClass
    {
        /// <summary>
        /// 控制 IO 点位
        /// </summary>
        private readonly Guid controlIOGuid;

        /// <summary>
        /// 伸出到位 IO 点位
        /// </summary>
        private readonly Guid stretchLimitIOGuid;

        /// <summary>
        /// 缩回到位 IO 点位
        /// </summary>
        private readonly Guid retractLimitIOGuid;

        /// <summary>
        /// 创建单控双限位气缸
        /// </summary>
        /// <param name="subMMAlias">子机械模组别名</param>
        /// <param name="ioGuids">IO 点位 GUID：控制、伸出到位、缩回到位（限位可传空，表示该方向不检测）</param>
        public SingleActDualLimCy(SubMMAlias subMMAlias, IEnumerable<Guid> ioGuids) : base(subMMAlias, ioGuids, 3, 1)
        {
            controlIOGuid = IOGuids[0];
            stretchLimitIOGuid = IOGuids[1];
            retractLimitIOGuid = IOGuids[2];
        }

        /// <summary>
        /// 气缸伸出
        /// </summary>
        /// <returns>是否在超时前到达伸出位</returns>
        public override bool Stretch()
        {
            WriteIO(controlIOGuid, true);

            if (WaitIO(stretchLimitIOGuid, InPosLevel, CylinderDelay) && WaitIO(retractLimitIOGuid, !InPosLevel, CylinderDelay))
            {
                base.OnStretchFinished();
                return true;
            }

            return false;
        }

        /// <summary>
        /// 气缸缩回
        /// </summary>
        /// <returns>是否在超时前到达缩回位</returns>
        public override bool Retract()
        {
            WriteIO(controlIOGuid, false);

            if (WaitIO(stretchLimitIOGuid, !InPosLevel, CylinderDelay) && WaitIO(retractLimitIOGuid, InPosLevel, CylinderDelay))
            {
                base.OnRetractFinished();
                return true;
            }

            return false;
        }

        protected override ECylinderPosType _GetCylinderPosType()
        {
            if (ReadIO(stretchLimitIOGuid) == InPosLevel && ReadIO(retractLimitIOGuid) != InPosLevel)
            {
                return ECylinderPosType.Stretch;
            }

            return ECylinderPosType.Retract;
        }
    }
}
