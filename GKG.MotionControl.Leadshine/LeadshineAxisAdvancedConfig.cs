using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 轴驱动高级参数（平台标准轴配置没有、由厂商驱动自行解释的参数）。
    /// 由"电气管理 → 轴配置 → 轴驱动高级参数"编辑，按轴保存到 AxisInformation.AxisDriverCfgInfo。
    /// </summary>
    public sealed class LeadshineAxisAdvancedConfig : INotifyPropertyChanged
    {
        private int _axisNo;
        private int _homingModeOverride = -1;
        private int _homingVelocityMode;
        private bool _homeHighValid;
        private bool _softLimitEnabled;
        private double _sCurveTime;
        private string _servoOutput = string.Empty;
        private bool _elValid = true;
        private bool _elHighValid = true;
        private int _elStopMode;
        private bool _emgValid;
        private bool _emgHighValid;
        private bool _almValid = true;
        private bool _inpValid;

        public int AxisNo { get => _axisNo; set => SetField(ref _axisNo, value); }

        /// <summary>回零模式覆盖：-1 = 使用平台轴配置；0~12 = 雷赛 dmc_set_homemode mode</summary>
        public int HomingModeOverride { get => _homingModeOverride; set => SetField(ref _homingModeOverride, value); }
        /// <summary>回零速度模式：0 低速 / 1 高速</summary>
        public int HomingVelocityMode { get => _homingVelocityMode; set => SetField(ref _homingVelocityMode, value); }
        /// <summary>原点信号高电平有效</summary>
        public bool HomeHighValid { get => _homeHighValid; set => SetField(ref _homeHighValid, value); }

        /// <summary>启用软限位（平台轴配置只有上下限，没有 enable）</summary>
        public bool SoftLimitEnabled { get => _softLimitEnabled; set => SetField(ref _softLimitEnabled, value); }
        /// <summary>S 曲线时间(s)，0 表示不用</summary>
        public double SCurveTime { get => _sCurveTime; set => SetField(ref _sCurveTime, value); }
        /// <summary>伺服使能输出点：D_00008 / C_00105，空表示不做使能控制</summary>
        public string ServoOutput { get => _servoOutput; set => SetField(ref _servoOutput, value ?? string.Empty); }

        /// <summary>硬限位有效</summary>
        public bool ElValid { get => _elValid; set => SetField(ref _elValid, value); }
        /// <summary>硬限位高电平有效</summary>
        public bool ElHighValid { get => _elHighValid; set => SetField(ref _elHighValid, value); }
        /// <summary>硬限位停止方式：0 立即停止 / 1 减速停止</summary>
        public int ElStopMode { get => _elStopMode; set => SetField(ref _elStopMode, value); }

        /// <summary>急停有效</summary>
        public bool EmgValid { get => _emgValid; set => SetField(ref _emgValid, value); }
        /// <summary>急停高电平有效</summary>
        public bool EmgHighValid { get => _emgHighValid; set => SetField(ref _emgHighValid, value); }

        /// <summary>报警信号有效</summary>
        public bool AlmValid { get => _almValid; set => SetField(ref _almValid, value); }
        /// <summary>到位信号有效</summary>
        public bool InpValid { get => _inpValid; set => SetField(ref _inpValid, value); }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public LeadshineAxisAdvancedConfig Clone() => (LeadshineAxisAdvancedConfig)MemberwiseClone();
    }
}
