using GF_Gereric;
using GKG;
using GKG.ElectronicControl.Leadshine.Native;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 雷赛 PCI-3C00 运控卡驱动（P1 骨架 + 单轴/IO 基础实现）。
    /// <para>已完成：初始化/关闭/版本、位置读取、状态位解析、本地 IO、CAN 扩展 IO、AD、单轴绝对/相对/连续/停止/回零/使能/报警复位、2 轴直线插补。</para>
    /// <para>待后续：3 轴插补、圆弧、软限位读写细则、A 类命令（本期不做）。</para>
    /// </summary>
    public class MotionControlLeadshine : MotionControlBase, IMotionControl
    {
        private readonly ILtdmcApi _api;
        private LeadshineMotionCardConfig _config = new();
        private readonly Dictionary<int, LeadshineAxisAdvancedConfig> _pendingAxisExtras = new();
        private ushort _cardNo;

        private ChannelInfoList _analogChannelList = new();
        private ChannelInfoList _stateChannelList = new();
        private readonly List<string> _ioIds = new();

        public MotionControlLeadshine()
            : this(new LtdmcApi(), new LeadshineMotionCardConfig())
        {
        }

        public MotionControlLeadshine(byte[] cfgInfo)
            : this(new LtdmcApi(), ParseConfig(cfgInfo))
        {
        }

        /// <summary>可注入原生接口（单元测试用 MockLtdmcApi）。</summary>
        public MotionControlLeadshine(ILtdmcApi api, LeadshineMotionCardConfig config)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            ApplyConfig(config);
        }

        private static LeadshineMotionCardConfig ParseConfig(byte[] cfgInfo)
        {
            if (cfgInfo == null || cfgInfo.Length == 0) return new LeadshineMotionCardConfig();
            try
            {
                return JsonObjConvert.FromJSonBytes<LeadshineMotionCardConfig>(cfgInfo) ?? new LeadshineMotionCardConfig();
            }
            catch
            {
                return new LeadshineMotionCardConfig();
            }
        }

        private void ApplyConfig(LeadshineMotionCardConfig config)
        {
            _config = config ?? new LeadshineMotionCardConfig();
            _config.Normalize();
            _supportAxisNum = _config.AxisCount;
            _supportAnalogNum = _config.AnalogChannelCount;
            RebuildChannels();
        }

        private void RebuildChannels()
        {
            _stateChannelList = new ChannelInfoList();
            _analogChannelList = new ChannelInfoList();
            _ioIds.Clear();

            for (ushort i = 0; i < _config.LocalInputCount; i++)
            {
                string id = LeadshineChannelMap.CreateLocalChannelId(AnalogStateReadWriteMode.ReadOnly, i);
                _stateChannelList.Add(new ChannelInfo { ChannelID = id, ReadWriteMode = AnalogStateReadWriteMode.ReadOnly });
                _ioIds.Add(id);
            }
            for (ushort i = 0; i < _config.LocalOutputCount; i++)
            {
                string id = LeadshineChannelMap.CreateLocalChannelId(AnalogStateReadWriteMode.ReadWrite, i);
                _stateChannelList.Add(new ChannelInfo { ChannelID = id, ReadWriteMode = AnalogStateReadWriteMode.ReadWrite });
                _ioIds.Add(id);
            }
            for (int node = 1; node <= _config.CanNodeCount; node++)
            {
                for (int bit = 0; bit < 16; bit++)
                {
                    string inId = LeadshineChannelMap.CreateCanChannelId(node, true, bit);
                    _stateChannelList.Add(new ChannelInfo { ChannelID = inId, ReadWriteMode = AnalogStateReadWriteMode.ReadOnly });
                    _ioIds.Add(inId);
                }
                for (int bit = 0; bit < 16; bit++)
                {
                    string outId = LeadshineChannelMap.CreateCanChannelId(node, false, bit);
                    _stateChannelList.Add(new ChannelInfo { ChannelID = outId, ReadWriteMode = AnalogStateReadWriteMode.ReadWrite });
                    _ioIds.Add(outId);
                }
            }
            for (int ch = 0; ch < _config.AnalogChannelCount; ch++)
            {
                _analogChannelList.Add(new ChannelInfo
                {
                    ChannelID = LeadshineChannelMap.CreateAnalogChannelId(ch),
                    ReadWriteMode = AnalogStateReadWriteMode.ReadOnly
                });
            }

            _supportIoStateNum = _stateChannelList.Count;
        }

        private void Check(short rtn, int errCode, string message)
        {
            if (rtn != 0)
            {
                throw new GKGException(errCode, message, $"LTDMC 返回码 {rtn}");
            }
        }

        #region 初始化 / 关闭

        private int IniMotionCardCore(int cardNo)
        {
            base.IniMotionCard(cardNo);

            short cardNum = _api.dmc_board_init();
            if (cardNum <= 0)
            {
                throw new GKGException(MotionErrCodeConsts.ERR_MOTION_INIT_FAIL, "运控卡初始化失败", $"dmc_board_init 返回 {cardNum}");
            }

            ushort num = 0;
            uint[] cardTypes = new uint[8];
            ushort[] cardIds = new ushort[8];
            Check(_api.dmc_get_CardInfList(ref num, cardTypes, cardIds), MotionErrCodeConsts.ERR_MOTION_INIT_FAIL, "获取运控卡列表失败");

            _cardNo = (ushort)_config.CardNo;
            if (num > 0 && _cardNo >= num)
            {
                _cardNo = 0;
            }

            ConfigureAxes();
            ConnectCanNodes();
            return 0;
        }

        private int CloseMotionCardCore(int cardNo)
        {
            base.CloseMotionCard(cardNo);
            return _api.dmc_board_close();
        }

        private int GetCardSoftVersion()
        {
            uint libVer = 0;
            _api.dmc_get_card_lib_version(ref libVer);
            return unchecked((int)libVer);
        }

        private void ConfigureAxes()
        {
            MotionControlFactoryParameter[]? parameters = MotionControlFactoryParameters?.Parameters;
            if (parameters == null)
            {
                return;
            }

            foreach (MotionControlFactoryParameter parameter in parameters)
            {
                if (parameter.AxisNo < 0 || parameter.AxisNo >= _supportAxisNum) continue;
                ushort axis = (ushort)parameter.AxisNo;

                // 标准运动参数来自平台"电气管理→轴配置"（SetFactoryParameters 注入）
                double equiv = parameter.PulseRatioParameters.PulseRatio * 1000.0;
                if (double.IsFinite(equiv) && equiv > 0)
                {
                    _api.dmc_set_equiv(_cardNo, axis, equiv);
                }
                _api.dmc_set_pulse_outmode(_cardNo, axis, (ushort)parameter.PulseOutputMode);
                _api.dmc_set_counter_inmode(_cardNo, axis, (ushort)parameter.PulseInputMode);

                LeadshineAxisAdvancedConfig? extra;
                _pendingAxisExtras.TryGetValue(axis, out extra);

                // 软限位：上下限来自平台轴配置，enable 来自轴驱动高级参数（平台无 enable 字段）
                double softN = parameter.AxisSoftLimit.NegativeLimit;
                double softP = parameter.AxisSoftLimit.PositiveLimit;
                bool softEnable = extra?.SoftLimitEnabled == true
                    && softP > softN
                    && !(softP == 0 && softN == 0);
                Check(_api.dmc_set_softlimit_unit(_cardNo, axis, softEnable ? (ushort)1 : (ushort)0, 0, 0, softN, softP),
                    MotionErrCodeConsts.ERR_MOTION_SETSOFTLIMIT_FAIL, "设置软限位失败");

                // 厂商扩展参数（来自"轴驱动高级参数"）
                if (extra != null)
                {
                    _api.dmc_set_el_mode(_cardNo, axis,
                        extra.ElValid ? (ushort)1 : (ushort)0,
                        extra.ElHighValid ? (ushort)1 : (ushort)0,
                        (ushort)extra.ElStopMode);
                    _api.dmc_set_emg_mode(_cardNo, axis,
                        extra.EmgValid ? (ushort)1 : (ushort)0,
                        extra.EmgHighValid ? (ushort)1 : (ushort)0);
                    if (extra.SCurveTime > 0)
                    {
                        _api.dmc_set_s_profile(_cardNo, axis, 0, extra.SCurveTime);
                    }
                }

                _api.dmc_set_dec_stop_time(_cardNo, axis, 0.1);
            }
        }

        private void ConnectCanNodes()
        {
            for (int node = 1; node <= _config.CanNodeCount; node++)
            {
                // 逐个连接 CAN 扩展节点；失败不阻断启动，由日志/状态界面提示
                _api.nmc_set_connect_state(_cardNo, (ushort)node, 1, 0);
            }

            for (int ch = 0; ch < _config.AnalogChannelCount; ch++)
            {
                _api.nmc_set_ad_mode(_cardNo, (ushort)_config.AnalogNodeId, (ushort)ch, 0, 0);
            }
        }

        #endregion

        #region 轴状态 / 位置

        private bool GetAxisState(int axis, MotionControlAxisStatus motionStatus)
        {
            if (axis < 0 || axis >= _supportAxisNum) return false;
            uint io = _api.dmc_axis_io_status(_cardNo, (ushort)axis);
            switch (motionStatus)
            {
                case MotionControlAxisStatus.Origin: return (io & LtdmcConsts.IO_ORG) != 0;
                case MotionControlAxisStatus.Alarm: return (io & LtdmcConsts.IO_ALM) != 0;
                case MotionControlAxisStatus.PositiveLimit: return (io & LtdmcConsts.IO_EL_POS) != 0;
                case MotionControlAxisStatus.NegativeLimit: return (io & LtdmcConsts.IO_EL_NEG) != 0;
                case MotionControlAxisStatus.Inp: return (io & LtdmcConsts.IO_INP) != 0;
                case MotionControlAxisStatus.EZ: return (io & LtdmcConsts.IO_EZ) != 0;
                case MotionControlAxisStatus.Ready: return (io & LtdmcConsts.IO_RDY) != 0;
                case MotionControlAxisStatus.ServoEnable: return GetServoOutputState(axis);
                case MotionControlAxisStatus.Running: return _api.dmc_check_done(_cardNo, (ushort)axis) == 0;
                default: return false;
            }
        }

        private bool GetAxisState(Guid guid, MotionControlAxisStatus motionStatus)
            => GetAxisState(GetAxisByGuid(guid), motionStatus);

        private bool GetServoOutputState(int axis)
        {
            if (!_pendingAxisExtras.TryGetValue(axis, out LeadshineAxisAdvancedConfig? extra)) return false;
            return !string.IsNullOrWhiteSpace(extra.ServoOutput) && _ReadState(extra.ServoOutput);
        }

        protected override double _GetAxisPos(int axis, MotionControlAxisPositionType motionAxisType)
        {
            double pos = 0;
            ushort a = (ushort)axis;
            switch (motionAxisType)
            {
                case MotionControlAxisPositionType.Command:
                    _api.dmc_get_position_unit(_cardNo, a, ref pos);
                    break;
                case MotionControlAxisPositionType.Target:
                    _api.dmc_get_target_position_unit(_cardNo, a, ref pos);
                    break;
                default: // Actual / EncoderInternal / Encoder
                    _api.dmc_get_encoder_unit(_cardNo, a, ref pos);
                    break;
            }
            return pos;
        }

        private double GetAxisPos(Guid guid, MotionControlAxisPositionType motionAxisType)
            => _GetAxisPos(GetAxisByGuid(guid), motionAxisType);

        private double SetAxisPos(int axis, double axisPos, MotionControlAxisPositionType positionType)
        {
            if (positionType == MotionControlAxisPositionType.Command)
            {
                Check(_api.dmc_set_position_unit(_cardNo, (ushort)axis, axisPos), MotionErrCodeConsts.ERR_MOTION_BADPARAM, "设置轴指令位置失败");
            }
            else
            {
                // 编码器位置（里程计数清零等）
                Check(_api.dmc_set_encoder_unit(_cardNo, (ushort)axis, axisPos), MotionErrCodeConsts.ERR_MOTION_BADPARAM, "设置轴编码器位置失败");
            }
            return axisPos;
        }

        private double SetAxisPos(int axis, double axisPos)
            => SetAxisPos(axis, axisPos, MotionControlAxisPositionType.Command);

        private double GetAxisPlanSpeed(int axis)
        {
            double minVel = 0, maxVel = 0, tAcc = 0, tDec = 0, stopVel = 0;
            _api.dmc_get_profile_unit(_cardNo, (ushort)axis, ref minVel, ref maxVel, ref tAcc, ref tDec, ref stopVel);
            return maxVel;
        }

        private double GetAxisActualSpeed(int axis)
        {
            double speed = 0;
            _api.dmc_read_current_speed_unit(_cardNo, (ushort)axis, ref speed);
            return speed;
        }

        #endregion

        #region 单轴运动

        private int AbsoluteMove(Guid guid, int motionType, double pos, double startSpeed, double maxSpeed,
            double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            int axis = GetAxisByGuid(guid);
            SetProfile(axis, startSpeed, maxSpeed, accTimeT, decTimeT);
            Check(_api.dmc_pmove_unit(_cardNo, (ushort)axis, pos, LtdmcConsts.PosModeAbsolute),
                MotionErrCodeConsts.ERR_MOTION_ABSULOTEMOVE_FAIL, "绝对运动失败");
            return 0;
        }

        private int RelativeMove(Guid guid, int motionType, double pos, double startSpeed, double maxSpeed,
            double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            int axis = GetAxisByGuid(guid);
            SetProfile(axis, startSpeed, maxSpeed, accTimeT, decTimeT);
            Check(_api.dmc_pmove_unit(_cardNo, (ushort)axis, pos, LtdmcConsts.PosModeRelative),
                MotionErrCodeConsts.ERR_MOTION_RELATIVEMOVE_FAIL, "相对运动失败");
            return 0;
        }

        private int VelocityMove(Guid guid, int motionType, double startSpeed, double maxSpeed,
            double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            int axis = GetAxisByGuid(guid);
            ushort dir = maxSpeed >= 0 ? (ushort)1 : (ushort)0;
            SetProfile(axis, startSpeed, Math.Abs(maxSpeed), accTimeT, decTimeT);
            Check(_api.dmc_vmove(_cardNo, (ushort)axis, dir),
                MotionErrCodeConsts.ERR_MOTION_VELOCITYMOVE_FAIL, "连续运动失败");
            return 0;
        }

        private void SetProfile(int axis, double startSpeed, double maxSpeed, double accTime, double decTime)
        {
            double stopVel = 0;
            if (_pendingAxisExtras.TryGetValue(axis, out LeadshineAxisAdvancedConfig? extra) && extra.SCurveTime > 0)
            {
                // 每次运动前重新下发 S 段时间（现场 SCurve=0.05）
                _api.dmc_set_s_profile(_cardNo, (ushort)axis, 0, extra.SCurveTime);
            }
            Check(_api.dmc_set_profile_unit(_cardNo, (ushort)axis,
                Math.Max(0, startSpeed), Math.Abs(maxSpeed),
                Math.Max(0.001, accTime), Math.Max(0.001, decTime), stopVel),
                MotionErrCodeConsts.ERR_MOTION_BADPARAM, "设置速度曲线失败");
        }

        private int AxisStop(Guid guid, MotionControlAxisStopTypeConstants motionStopType)
            => AxisStop(GetAxisByGuid(guid), motionStopType);

        private int AxisStop(int axisNo, MotionControlAxisStopTypeConstants motionStopType)
        {
            ushort mode = motionStopType == MotionControlAxisStopTypeConstants.ImmediateStop
                ? LtdmcConsts.StopImmediate
                : LtdmcConsts.StopDeceleration;
            Check(_api.dmc_stop(_cardNo, (ushort)axisNo, mode), MotionErrCodeConsts.ERR_MOTION_MOVE_FAIL, "轴停止失败");
            return 0;
        }

        private int AxisHome(Guid guid)
        {
            int axis = GetAxisByGuid(guid);
            MotionControlFactoryParameter? parameter = MotionControlFactoryParameters?.FindByAxisNo(axis);
            MotionControlAxisHomingParameters homing = parameter?.AxisHomingParameters ?? new MotionControlAxisHomingParameters();
            _pendingAxisExtras.TryGetValue(axis, out LeadshineAxisAdvancedConfig? extra);

            bool homeHighValid = extra?.HomeHighValid ?? (parameter?.AxisStateLogicParameters.StateReverse == true);
            _api.dmc_set_home_pin_logic(_cardNo, (ushort)axis, homeHighValid ? (ushort)1 : (ushort)0, 0);
            SetProfile(axis, homing.HomingInitialSpeed, homing.HomingMaximumSpeed,
                homing.HomingAccelerationTime, homing.HomingAccelerationTime);

            ushort homeMode = extra != null && extra.HomingModeOverride >= 0
                ? (ushort)extra.HomingModeOverride
                : LeadshineHomingMap.FromPlatform(homing.HomingMode);
            ushort homeDir = homing.HomingDirection == 0 ? (ushort)0 : (ushort)1;
            ushort homeVelMode = extra?.HomingVelocityMode == 1 ? (ushort)1 : (ushort)0;
            Check(_api.dmc_set_homemode(_cardNo, (ushort)axis, homeDir, homeVelMode, homeMode, 0),
                MotionErrCodeConsts.ERR_MOTION_AXISHOME_FAIL, "设置回零模式失败");
            Check(_api.dmc_home_move(_cardNo, (ushort)axis), MotionErrCodeConsts.ERR_MOTION_AXISHOME_FAIL, "启动回零失败");
            return 0;
        }

        private int AxisEnabled(int axis, bool isEnabled)
        {
            if (!_pendingAxisExtras.TryGetValue(axis, out LeadshineAxisAdvancedConfig? extra)
                || string.IsNullOrWhiteSpace(extra.ServoOutput))
            {
                // 未配置使能输出点：视为常使能，直接成功
                return 0;
            }
            _WriteState(extra.ServoOutput, isEnabled);
            return 0;
        }

        private int WaitAxisStop(Guid guid, int timeOut)
        {
            int axis = GetAxisByGuid(guid);
            var sw = Stopwatch.StartNew();
            while (_api.dmc_check_done(_cardNo, (ushort)axis) == 0)
            {
                if (timeOut > 0 && sw.ElapsedMilliseconds > timeOut)
                {
                    throw new GKGException(MotionErrCodeConsts.ERR_MOTION_ROBOT_MOVE_TIMEOUT, "等待轴停止超时", $"轴{axis} 超时 {timeOut}ms");
                }
                Thread.Sleep(2);
            }
            return 0;
        }

        private int ClearAxisAlarm(Guid guid)
        {
            int axis = GetAxisByGuid(guid);
            Check(_api.dmc_clear_stop_reason(_cardNo, (ushort)axis), MotionErrCodeConsts.ERR_MOTION_MOVE_FAIL, "清除轴报警失败");
            return 0;
        }

        private int TwoAxisLinearInterpolation(Guid[] guids, int coordinateSystemNo, double[] targetPos, int motionType,
            double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
        {
            if (guids == null || guids.Length != 2) throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "2 轴直线插补参数错误", "Guids 长度必须为 2");
            ushort[] axes = { (ushort)GetAxisByGuid(guids[0]), (ushort)GetAxisByGuid(guids[1]) };
            Check(_api.dmc_set_vector_profile_unit(_cardNo, (ushort)coordinateSystemNo,
                Math.Max(0, startSpeed), Math.Abs(maxSpeed), Math.Max(0.001, accTimeT), Math.Max(0.001, decTimeT), 0),
                MotionErrCodeConsts.ERR_MOTION_BADPARAM, "设置插补速度曲线失败");
            Check(_api.dmc_line_unit(_cardNo, (ushort)coordinateSystemNo, 2, axes, targetPos, LtdmcConsts.PosModeAbsolute),
                MotionErrCodeConsts.ERR_MOTION_INTERPOLATION_FAIL, "2 轴直线插补失败");
            return 0;
        }

        #endregion

        #region IO

        protected override bool _ReadState(string channelID)
        {
            if (channelID.StartsWith("D_", StringComparison.OrdinalIgnoreCase) ||
                channelID.StartsWith("C_", StringComparison.OrdinalIgnoreCase))
            {
                if (!LeadshineLegacyAddress.TryConvertState(channelID, false, out string converted))
                    throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "IO 通道解析失败", channelID);
                channelID = converted;
            }

            if (LeadshineChannelMap.TryParseCanChannelId(channelID, out int node, out bool input, out int bit))
            {
                if (input)
                {
                    ushort value = 0;
                    _api.nmc_read_inbit(_cardNo, (ushort)node, (ushort)bit, ref value);
                    return value != 0;
                }
                uint port = 0;
                _api.nmc_read_outport(_cardNo, (ushort)node, 0, ref port);
                return ((port >> bit) & 1u) != 0;
            }

            LeadshineChannelMap.SplitLocalChannelId(channelID, out AnalogStateReadWriteMode mode, out ushort bitno);
            return mode == AnalogStateReadWriteMode.ReadOnly
                ? _api.dmc_read_inbit(_cardNo, bitno) == 1
                : _api.dmc_read_outbit(_cardNo, bitno) == 1;
        }

        protected override void _WriteState(string channelID, bool value)
        {
            if (channelID.StartsWith("D_", StringComparison.OrdinalIgnoreCase) ||
                channelID.StartsWith("C_", StringComparison.OrdinalIgnoreCase))
            {
                if (!LeadshineLegacyAddress.TryConvertState(channelID, false, out string converted))
                    throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "IO 通道解析失败", channelID);
                channelID = converted;
            }

            if (LeadshineChannelMap.TryParseCanChannelId(channelID, out int node, out bool input, out int bit))
            {
                if (input) throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "IO 写入失败", $"不能写输入通道 {channelID}");
                _api.nmc_write_outbit(_cardNo, (ushort)node, (ushort)bit, value ? (ushort)1 : (ushort)0);
                return;
            }

            LeadshineChannelMap.SplitLocalChannelId(channelID, out AnalogStateReadWriteMode mode, out ushort bitno);
            if (mode == AnalogStateReadWriteMode.ReadOnly)
            {
                throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "IO 写入失败", $"不能写输入通道 {channelID}");
            }
            _api.dmc_write_outbit(_cardNo, bitno, value ? (ushort)1 : (ushort)0);
        }

        protected override decimal _ReadAnlog(string channelID)
        {
            if (!LeadshineChannelMap.TryParseAnalogChannelId(channelID, out int channel))
            {
                throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "模拟量读取失败", $"非法通道 {channelID}");
            }
            double value = 0;
            _api.nmc_get_ad_input(_cardNo, (ushort)_config.AnalogNodeId, (ushort)channel, ref value);
            return (decimal)value;
        }

        protected override void _WriteAnlog(string channelID, decimal value)
        {
            throw new NotSupportedException("雷赛 3C00 驱动当前仅支持 AD 读取，DA 输出后续实现");
        }

        protected override ChannelInfo _GetAnalogChannelInfo(string channelID) => _analogChannelList.Find(channelID);

        protected override ChannelInfo _GetStateChannelInfo(string channelID) => _stateChannelList.Find(channelID);

        protected override ChannelInfoList _GetAnalogChannelInfos() => _analogChannelList;

        protected override ChannelInfoList _GetStateChannelInfos() => _stateChannelList;

        private bool GetInputState(int ioChannel) => _ReadState(LeadshineChannelMap.CreateLocalChannelId(AnalogStateReadWriteMode.ReadOnly, (ushort)ioChannel));

        private bool GetOutputState(int ioChannel) => _ReadState(LeadshineChannelMap.CreateLocalChannelId(AnalogStateReadWriteMode.ReadWrite, (ushort)ioChannel));

        private bool GetInOutputState(Guid guid)
        {
            int index = GetIoByGuid(guid);
            return index >= 0 && index < _ioIds.Count && _ReadState(_ioIds[index]);
        }

        private double GetInputNum(int ioChannel) => (double)_ReadAnlog(LeadshineChannelMap.CreateAnalogChannelId(ioChannel));

        #endregion

        #region IMotionControl 显式实现

        int IMotionControl.IniMotionCard(int cardNo, byte[] cfgInfo)
        {
            if (cfgInfo != null && cfgInfo.Length > 0)
            {
                ApplyConfig(ParseConfig(cfgInfo));
            }
            return IniMotionCardCore(cardNo);
        }

        int IMotionControl.CloseMotionCard(int cardNo) => CloseMotionCardCore(cardNo);

        void IMotionControl.SetAxisCfgInfo(int axisNo, byte[] cfgInfo)
        {
            if (cfgInfo == null || cfgInfo.Length == 0)
            {
                return;
            }
            try
            {
                LeadshineAxisAdvancedConfig? cfg = JsonObjConvert.FromJSonBytes<LeadshineAxisAdvancedConfig>(cfgInfo);
                if (cfg != null)
                {
                    cfg.AxisNo = axisNo;
                    _pendingAxisExtras[axisNo] = cfg;
                }
            }
            catch (Exception ex)
            {
                throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "轴驱动高级参数解析失败", $"轴{axisNo}: {ex.Message}");
            }
        }

        int IMotionControl.GetCardSoftVersion() => GetCardSoftVersion();

        MotionControl_Cmd_Response_Base IMotionControl.ExecCmd(string cmdID, MotionControl_Cmd_Param_Base param)
        {
            switch (cmdID)
            {
                case MotionControlCategoryBaseCmdIds.GetAxisState:
                    if (param is GetAxisStateByAxisCommandParam byAxis)
                        return new GetAxisStateCommandResponse(GetAxisState(byAxis.Axis, byAxis.MotionStatus));
                    if (param is GetAxisStateByGuidCommandParam byGuid)
                        return new GetAxisStateCommandResponse(GetAxisState(byGuid.Guid, byGuid.MotionStatus));
                    break;

                case MotionControlCategoryBaseCmdIds.GetAxisPos:
                    if (param is GetAxisPosByAxisCommandParam posByAxis)
                        return new GetAxisPosCommandResponse(_GetAxisPos(posByAxis.Axis, posByAxis.MotionAxisType));
                    if (param is GetAxisPosByGuidCommandParam posByGuid)
                        return new GetAxisPosCommandResponse(GetAxisPos(posByGuid.Guid, posByGuid.MotionAxisType));
                    break;

                case MotionControlCategoryBaseCmdIds.SetAxisPos:
                    if (param is SetAxisPosCommandParam setPos)
                        return new SetAxisPosCommandResponse(SetAxisPos(setPos.Axis, setPos.AxisPos, setPos.PositionType));
                    break;

                case MotionControlCategoryBaseCmdIds.AbsoluteMove:
                    if (param is AbsoluteMoveCommandParam abs)
                        return new AbsoluteMoveCommandResponse(AbsoluteMove(abs.Guid, abs.MotionType, abs.Pos, abs.StartSpeed, abs.MaxSpeed, abs.AccTimeT, abs.DecTimeT, abs.AccTimeS, abs.DecTimeS));
                    break;

                case MotionControlCategoryBaseCmdIds.RelativeMove:
                    if (param is RelativeMoveCommandParam rel)
                        return new RelativeMoveCommandResponse(RelativeMove(rel.Guid, rel.MotionType, rel.Pos, rel.StartSpeed, rel.MaxSpeed, rel.AccTimeT, rel.DecTimeT, rel.AccTimeS, rel.DecTimeS));
                    break;

                case MotionControlCategoryBaseCmdIds.VelocityMove:
                    if (param is VelocityMoveCommandParam vel)
                        return new VelocityMoveCommandResponse(VelocityMove(vel.Guid, vel.MotionType, vel.StartSpeed, vel.MaxSpeed, vel.AccTimeT, vel.DecTimeT, vel.AccTimeS, vel.DecTimeS));
                    break;

                case MotionControlCategoryBaseCmdIds.AxisStop:
                    if (param is AxisStopCommandParam stopByGuid)
                        return new AxisStopCommandResponse(AxisStop(stopByGuid.Guid, stopByGuid.MotionStopType));
                    if (param is AxisStopByNoCommandParam stopByNo)
                        return new AxisStopCommandResponse(AxisStop(stopByNo.AxisNo, stopByNo.MotionStopType));
                    break;

                case MotionControlCategoryBaseCmdIds.AxisHome:
                    if (param is AxisHomeCommandParam home)
                        return new AxisHomeCommandResponse(AxisHome(home.Guid));
                    break;

                case MotionControlCategoryBaseCmdIds.AxisEnabled:
                    if (param is AxisEnabledCommandParam enabled)
                        return new AxisEnabledCommandResponse(AxisEnabled(enabled.Axis, enabled.IsEnabled));
                    break;

                case MotionControlCategoryBaseCmdIds.WaitAxisStop:
                    if (param is WaitAxisStopCommandParam wait)
                        return new WaitAxisStopCommandResponse(WaitAxisStop(wait.Guid, wait.TimeOut));
                    break;

                case MotionControlCategoryBaseCmdIds.ClearAxisAlarm:
                    if (param is ClearAxisAlarmCommandParam clear)
                        return new ClearAxisAlarmCommandResponse(ClearAxisAlarm(clear.Guid));
                    break;

                case MotionControlCategoryBaseCmdIds.GetAxisPlanSpeed:
                    if (param is GetAxisPlanSpeedByAxisCommandParam planByAxis)
                        return new GetAxisPlanSpeedCommandResponse(GetAxisPlanSpeed(planByAxis.Axis));
                    if (param is GetAxisPlanSpeedByGuidCommandParam planByGuid)
                        return new GetAxisPlanSpeedCommandResponse(GetAxisPlanSpeed(GetAxisByGuid(planByGuid.Guid)));
                    break;

                case MotionControlCategoryBaseCmdIds.GetAxisActualSpeed:
                    if (param is GetAxisActualSpeedByAxisCommandParam speedByAxis)
                        return new GetAxisActualSpeedCommandResponse(GetAxisActualSpeed(speedByAxis.Axis));
                    if (param is GetAxisActualSpeedByGuidCommandParam speedByGuid)
                        return new GetAxisActualSpeedCommandResponse(GetAxisActualSpeed(GetAxisByGuid(speedByGuid.Guid)));
                    break;

                case MotionControlCategoryBaseCmdIds.TwoAxisLinearInterpolation:
                    if (param is TwoAxisLinearInterpolationCommandParam line2)
                        return new TwoAxisLinearInterpolationCommandResponse(TwoAxisLinearInterpolation(line2.Guids, line2.CoordinateSystemNo, line2.TargetPos, line2.MotionType, line2.StartSpeed, line2.MaxSpeed, line2.AccTimeT, line2.DecTimeT, line2.AccTimeS, line2.DecTimeS));
                    break;

                case MotionControlCategoryBaseCmdIds.GetInputState:
                    if (param is GetInputStateCommandParam input)
                        return new GetInputStateCommandResponse(GetInputState(input.IoChannel));
                    break;

                case MotionControlCategoryBaseCmdIds.GetOutputState:
                    if (param is GetOutputStateCommandParam output)
                        return new GetOutputStateCommandResponse(GetOutputState(output.IoChannel));
                    break;

                case MotionControlCategoryBaseCmdIds.GetInOutputState:
                    if (param is GetInOutputStateCommandParam inOut)
                        return new GetInOutputStateCommandResponse(GetInOutputState(inOut.Guid));
                    break;

                case MotionControlCategoryBaseCmdIds.SetOutputState:
                    if (param is SetOutputStateCommandParam setOut)
                    {
                        GetInOutputState(setOut.Guid); // 校验 Guid 合法性
                        _WriteState(_ioIds[GetIoByGuid(setOut.Guid)], setOut.IsHave);
                        return new SetOutputStateCommandResponse(0);
                    }
                    break;

                case MotionControlCategoryBaseCmdIds.GetInputNum:
                    if (param is GetInputNumCommandParam ad)
                        return new GetInputNumCommandResponse(GetInputNum(ad.IoChannel));
                    break;

                // ===== P1 骨架：以下命令后续阶段实现 =====
                case MotionControlCategoryBaseCmdIds.SetAxisSoftLimit:
                case MotionControlCategoryBaseCmdIds.GetAxisSoftLimit:
                case MotionControlCategoryBaseCmdIds.ThreeAxisLinearInterpolation:
                case MotionControlCategoryBaseCmdIds.TwoAxisCircularInterpolation:
                case MotionControlCategoryBaseCmdIds.ThreeAxisCircularInterpolation:
                case MotionControlCategoryBaseCmdIds.SetAxisMoveParameter:
                case MotionControlCategoryBaseCmdIds.GetOutputNum:
                case MotionControlCategoryBaseCmdIds.GetInOutputNum:
                case MotionControlCategoryBaseCmdIds.SetInOutputNum:
                case MotionControlCategoryBaseCmdIds.WaitCrdMoveDone:
                    throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "命令尚未实现", $"命令 {cmdID} 属于后续阶段（P2/P3/P4），当前为 P1 骨架");

                default:
                    return base.execCmd(cmdID, param);
            }

            throw new GKGException(MotionErrCodeConsts.ERR_MOTION_BADPARAM, "命令参数不匹配", $"cmdID:{cmdID}, param:{param?.GetType().FullName ?? "null"}");
        }

        #endregion
    }
}

