namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 旧工程 Motion3C00_Card0*.ini 中与"安全/工艺"相关、平台出厂参数未覆盖的每轴扩展参数。
    /// </summary>
    public sealed class LeadshineAxisExtra
    {
        public int AxisNo { get; set; }

        /// <summary>脉冲输出模式（PulseMode）</summary>
        public int PulseOutputMode { get; set; }
        /// <summary>编码器计数模式（EncoderCountMode）</summary>
        public int EncoderCountMode { get; set; }
        /// <summary>原点信号高电平有效（HomeHighValid）</summary>
        public int HomeHighValid { get; set; }
        /// <summary>软限位使能（SlValid）</summary>
        public int SlValid { get; set; }

        /// <summary>硬限位使能（ElValid）</summary>
        public int ElValid { get; set; }
        /// <summary>硬限位逻辑（ElHighValid：1 高有效 / 0 低有效）</summary>
        public int ElHighValid { get; set; }
        /// <summary>硬限位停止方式（ElStopMode：0 立即停 / 1 减速停）</summary>
        public int ElStopMode { get; set; }

        /// <summary>急停使能（EMGValid）</summary>
        public int EmgValid { get; set; }
        /// <summary>急停逻辑（EMGHighValid）</summary>
        public int EmgHighValid { get; set; }

        /// <summary>报警信号有效（AlmValid）</summary>
        public int AlmValid { get; set; }
        /// <summary>到位信号有效（InpValid）</summary>
        public int InpValid { get; set; }

        /// <summary>S 曲线时间（s，0 表示不使用 S 曲线）</summary>
        public double SCurveTime { get; set; }
    }
}
