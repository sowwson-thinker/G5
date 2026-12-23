namespace GKG.ElectronicControl.Leadshine.Native
{
    /// <summary>
    /// 雷赛 DMC 系列常量（按厂商手册/例程整理，联调时逐项核对）。
    /// </summary>
    public static class LtdmcConsts
    {
        // dmc_axis_io_status 位定义（与 LTSMC 注释一致，DMC3000 需按手册复核）
        public const uint IO_ALM = 1u << 0;   // 伺服报警
        public const uint IO_EL_POS = 1u << 1;   // 正硬限位
        public const uint IO_EL_NEG = 1u << 2;   // 负硬限位
        public const uint IO_EMG = 1u << 3;   // 急停
        public const uint IO_ORG = 1u << 4;   // 原点
        public const uint IO_SL_POS = 1u << 6;   // 正软限位
        public const uint IO_SL_NEG = 1u << 7;   // 负软限位
        public const uint IO_INP = 1u << 8;   // 到位
        public const uint IO_EZ = 1u << 9;   // EZ
        public const uint IO_RDY = 1u << 10;  // 伺服准备
        public const uint IO_DSTP = 1u << 11;  // 减速停止

        // dmc_stop 停止模式
        public const ushort StopDeceleration = 0;
        public const ushort StopImmediate = 1;

        // dmc_pmove_unit 位置模式
        public const ushort PosModeRelative = 0;
        public const ushort PosModeAbsolute = 1;

        // dmc_set_pulse_outmode
        public const ushort PulseOutModePulseDir = 0;
        public const ushort PulseOutModeDoublePulse = 4;
        public const ushort PulseOutModeAB = 6;

        // 回零方向
        public const ushort HomeDirNegative = 0;
        public const ushort HomeDirPositive = 1;
    }
}
