namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 雷赛 DMC3000（LTDMC.dll）dmc_set_homemode 的 mode 定义（官方手册）。
    /// <para>注意：这是"卡内模式"，与平台 <c>MotionControlAxisHomingMode</c> 的枚举名称不是一一对应关系。</para>
    /// <para>DMC3C00 的后四轴只支持 0、1、2、10、11、12 六种模式。</para>
    /// </summary>
    public enum LeadshineDmcHomeMode : ushort
    {
        /// <summary>一次回零（找 ORG，触发即停）</summary>
        OnceOrigin = 0,
        /// <summary>一次回零加回找（找 ORG 边沿）</summary>
        OnceOriginWithBacktrack = 1,
        /// <summary>二次回零</summary>
        TwiceOrigin = 2,
        /// <summary>一次回零后再记一个同向 EZ 脉冲回零</summary>
        OnceOriginThenSameDirEz = 3,
        /// <summary>记一个 EZ 脉冲回零</summary>
        OneEz = 4,
        /// <summary>原点加反向 EZ</summary>
        OriginThenReverseEz = 5,
        /// <summary>原点锁存</summary>
        OriginLatch = 6,
        /// <summary>原点锁存加同向 EZ 锁存</summary>
        OriginLatchSameDirEzLatch = 7,
        /// <summary>单独记一个 EZ 锁存</summary>
        EzLatchOnly = 8,
        /// <summary>原点锁存加反向 EZ 锁存</summary>
        OriginLatchReverseEzLatch = 9,
        /// <summary>一次限位回零</summary>
        OnceLimit = 10,
        /// <summary>一次限位回零加反找（部分固件）</summary>
        OnceLimitWithBacktrack = 11,
        /// <summary>二次限位回零</summary>
        TwiceLimit = 12,
    }

    /// <summary>dmc_set_homemode 的第 4 参数 vel_mode（回零速度模式）。</summary>
    public enum LeadshineHomeVelocityMode : ushort
    {
        /// <summary>低速回零：使用 dmc_set_profile 的起始速度</summary>
        Low = 0,
        /// <summary>高速回零：使用 dmc_set_profile 的最大速度</summary>
        High = 1,
    }
}
