namespace GKG.ElectronicControl
{
    /// <summary>
    /// 运动控制驱动名常量。
    /// 用于统一 MotionControl 插件层与业务层之间的驱动标识。
    /// </summary>
    public static class MotionControlDriverNames
    {
        public const string GaoChAuto = "GaoChAuto";

        public const string GMCMini = "GMCMini";

        public const string Zmotion = "Zmotion";

        /// <summary>雷赛 PCI-3C00 运控卡驱动名。</summary>
        public const string Leadshine = "Leadshine";
    }
}
