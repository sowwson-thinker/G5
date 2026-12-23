namespace GKG.ElectronicControl.Leadshine
{
    using GKG;
    /// <summary>
    /// 回零参数解析：把"旧工程 HomeType / ini HomeMode"当作雷赛 dmc_set_homemode 的 mode 直传，
    /// 并支持每轴覆盖。
    /// <para>⚠ 平台 <c>MotionControlAxisHomingMode</c> 的名称与雷赛 mode 编号不等价：
    /// 平台 1=二次原点回零，雷赛 1=一次回零加回找；平台 2=负极限回零，雷赛 2=二次回零。
    /// 因此本驱动不按平台枚举名做语义转换，而是把数值当作"雷赛 mode"使用。</para>
    /// </summary>
    public static class LeadshineHomingMap
    {
        /// <summary>解析 dmc 回零模式（0~12 直传；overrides 中 >=0 的值优先）。</summary>
        public static ushort ResolveMode(int rawHomeModeOrHomeType, int[]? overrides, int axis)
        {
            if (overrides != null && axis >= 0 && axis < overrides.Length && overrides[axis] >= 0)
            {
                return (ushort)overrides[axis];
            }

            // 雷赛 DMC3000 有效 mode：0~12（其中 DMC3C00 后四轴仅 0/1/2/10/11/12）
            if (rawHomeModeOrHomeType is >= 0 and <= 12)
            {
                return (ushort)rawHomeModeOrHomeType;
            }

            // 未知值：按二次回零兜底（必须实机确认）
            return (ushort)LeadshineDmcHomeMode.TwiceOrigin;
        }

        /// <summary>解析 dmc 回零方向（0 负向 / 1 正向）。</summary>
        public static ushort ResolveDirection(int rawDirection, int[]? overrides, int axis)
        {
            if (overrides != null && axis >= 0 && axis < overrides.Length && overrides[axis] >= 0)
            {
                return (ushort)overrides[axis];
            }
            return rawDirection == 0 ? (ushort)0 : (ushort)1;
        }

        /// <summary>解析回零速度模式（0 低速 / 1 高速）。</summary>
        public static ushort ResolveVelocityMode(int rawVelMode, int[]? overrides, int axis)
        {
            if (overrides != null && axis >= 0 && axis < overrides.Length && overrides[axis] >= 0)
            {
                return (ushort)overrides[axis];
            }
            return rawVelMode == 1 ? (ushort)LeadshineHomeVelocityMode.High : (ushort)LeadshineHomeVelocityMode.Low;
        }

        /// <summary>
        /// 把平台语义化回零枚举转换为雷赛 dmc mode（仅在没有轴驱动高级参数覆盖时使用）。
        /// 平台枚举无法表达限位回零（10/11/12），因此"负极限回零"映射为 10，
        /// 实际项目建议在轴驱动高级参数里直接填雷赛 mode。
        /// </summary>
        public static ushort FromPlatform(MotionControlAxisHomingMode mode)
        {
            return mode switch
            {
                MotionControlAxisHomingMode.OnceOriginGoHome => 0,
                MotionControlAxisHomingMode.TwiceOriginGoHome => 2,
                MotionControlAxisHomingMode.NegativeGoHome => 10,
                MotionControlAxisHomingMode.EZGoHome => 3,
                MotionControlAxisHomingMode.FindEZStop => 4,
                MotionControlAxisHomingMode.FindEZLatchBack => 5,
                _ => 0
            };
        }
    }
}
