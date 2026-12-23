using System;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 雷赛 PCI-3C00 运控卡配置（全部由驱动配置面板编辑，平台以 JSON 保存到 MotionCardCfgInfo）。
    /// </summary>
    public sealed class LeadshineMotionCardConfig
    {
        /// <summary>卡号（多卡时区分，0 起）。</summary>
        public int CardNo { get; set; } = 0;

        /// <summary>轴数量（3C00 现场配置为 12）。</summary>
        public int AxisCount { get; set; } = 12;

        /// <summary>本地输入点数（D_000xx）。</summary>
        public int LocalInputCount { get; set; } = 16;

        /// <summary>本地输出点数（D_000xx）。</summary>
        public int LocalOutputCount { get; set; } = 16;

        /// <summary>CAN 扩展节点数量（每个节点按 16 入 / 16 出计）。</summary>
        public int CanNodeCount { get; set; } = 3;

        /// <summary>AD 模拟量通道数量（左右吸嘴压力，共 2 路）。</summary>
        public int AnalogChannelCount { get; set; } = 2;

        /// <summary>模拟量所在 CAN 节点号（现场为 3）。</summary>
        public int AnalogNodeId { get; set; } = 3;

        /// <summary>每轴参数（长度与 AxisCount 一致）。</summary>
        public LeadshineAxisConfig[] Axes { get; set; } = Array.Empty<LeadshineAxisConfig>();

        /// <summary>状态通道总数（本地输入 + 本地输出 + CAN 节点输入/输出）。</summary>
        public int StateChannelCount => LocalInputCount + LocalOutputCount + CanNodeCount * 32;

        public void Normalize()
        {
            if (CardNo < 0) CardNo = 0;
            if (AxisCount < 0) AxisCount = 0;
            if (LocalInputCount < 0) LocalInputCount = 0;
            if (LocalOutputCount < 0) LocalOutputCount = 0;
            if (CanNodeCount < 0) CanNodeCount = 0;
            if (AnalogChannelCount < 0) AnalogChannelCount = 0;
            if (AnalogNodeId < 0) AnalogNodeId = 0;

            var axes = new LeadshineAxisConfig[AxisCount];
            for (int i = 0; i < AxisCount; i++)
            {
                LeadshineAxisConfig? source = null;
                if (Axes != null)
                {
                    foreach (LeadshineAxisConfig item in Axes)
                    {
                        if (item != null && item.AxisNo == i) { source = item; break; }
                    }
                    // 兼容：若数组是按顺序给且 AxisNo 未填，按索引取
                    if (source == null && i < Axes.Length && Axes[i] != null && Axes[i].AxisNo == 0 && i != 0)
                    {
                        source = Axes[i];
                    }
                }
                axes[i] = source?.Clone() ?? new LeadshineAxisConfig();
                axes[i].AxisNo = i;
            }
            Axes = axes;
        }

        /// <summary>按轴号取轴配置。</summary>
        public LeadshineAxisConfig GetAxis(int axis)
        {
            if (axis < 0 || axis >= Axes.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(axis), $"轴号 {axis} 超出配置范围（0~{Axes.Length - 1}）");
            }
            return Axes[axis];
        }
    }
}
