using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 单轴配置（全部来自驱动配置面板，保存到卡片 JSON）。
    /// </summary>
    public sealed class LeadshineAxisConfig : INotifyPropertyChanged
    {
        private int _axisNo;
        private double _pulsePerMm = 100;
        private int _pulseOutputMode;
        private int _encoderCountMode = 3;
        private int _homingMode;
        private int _homingDirection;
        private int _homingVelocityMode;
        private bool _homeHighValid;
        private double _homingInitialSpeed;
        private double _homingMaxSpeed;
        private double _homingAccelerationTime = 0.1;
        private bool _softLimitEnabled;
        private double _softLimitNegative;
        private double _softLimitPositive;
        private bool _elValid = true;
        private bool _elHighValid = true;
        private int _elStopMode;
        private bool _emgValid;
        private bool _emgHighValid;
        private bool _almValid = true;
        private bool _inpValid;
        private double _sCurveTime;
        private string _servoOutput = string.Empty;

        /// <summary>轴号</summary>
        public int AxisNo { get => _axisNo; set => SetField(ref _axisNo, value); }
        /// <summary>脉冲数/毫米（旧工程 Motor 的 SpeedRatio，现场通常 100）</summary>
        public double PulsePerMm { get => _pulsePerMm; set => SetField(ref _pulsePerMm, value); }
        /// <summary>脉冲输出模式：0 脉冲+方向 / 4 双脉冲 / 6 AB 相</summary>
        public int PulseOutputMode { get => _pulseOutputMode; set => SetField(ref _pulseOutputMode, value); }
        /// <summary>编码器计数模式（雷赛 dmc_set_counter_inmode：0/2/3/4 AB 倍频，1 脉冲+方向）</summary>
        public int EncoderCountMode { get => _encoderCountMode; set => SetField(ref _encoderCountMode, value); }

        /// <summary>回零模式（雷赛 dmc mode 0~12）</summary>
        public int HomingMode { get => _homingMode; set => SetField(ref _homingMode, value); }
        /// <summary>回零方向：0 负向 / 1 正向</summary>
        public int HomingDirection { get => _homingDirection; set => SetField(ref _homingDirection, value); }
        /// <summary>回零速度模式：0 低速 / 1 高速</summary>
        public int HomingVelocityMode { get => _homingVelocityMode; set => SetField(ref _homingVelocityMode, value); }
        /// <summary>原点信号高电平有效（HomeHighValid）</summary>
        public bool HomeHighValid { get => _homeHighValid; set => SetField(ref _homeHighValid, value); }
        /// <summary>回零初速度(mm/s)</summary>
        public double HomingInitialSpeed { get => _homingInitialSpeed; set => SetField(ref _homingInitialSpeed, value); }
        /// <summary>回零最高速度(mm/s)</summary>
        public double HomingMaxSpeed { get => _homingMaxSpeed; set => SetField(ref _homingMaxSpeed, value); }
        /// <summary>回零加速时间(s)</summary>
        public double HomingAccelerationTime { get => _homingAccelerationTime; set => SetField(ref _homingAccelerationTime, value); }

        /// <summary>启用软限位</summary>
        public bool SoftLimitEnabled { get => _softLimitEnabled; set => SetField(ref _softLimitEnabled, value); }
        /// <summary>负向软限位(mm)</summary>
        public double SoftLimitNegative { get => _softLimitNegative; set => SetField(ref _softLimitNegative, value); }
        /// <summary>正向软限位(mm)</summary>
        public double SoftLimitPositive { get => _softLimitPositive; set => SetField(ref _softLimitPositive, value); }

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

        /// <summary>S 曲线时间(s)，0 表示不用 S 曲线</summary>
        public double SCurveTime { get => _sCurveTime; set => SetField(ref _sCurveTime, value); }
        /// <summary>伺服使能输出地址：D_00008 / C_00105，空表示不做使能控制</summary>
        public string ServoOutput { get => _servoOutput; set => SetField(ref _servoOutput, value ?? string.Empty); }

        public string DisplayName => $"轴{AxisNo}";

        public event PropertyChangedEventHandler? PropertyChanged;

        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public LeadshineAxisConfig Clone()
        {
            return (LeadshineAxisConfig)MemberwiseClone();
        }
    }
}
