using System.Collections.Generic;

namespace GKG.ElectronicControl.Leadshine.Native
{
    /// <summary>
    /// 无卡仿真实现：仅用于单元测试 / 无硬件联调。
    /// </summary>
    public sealed class MockLtdmcApi : ILtdmcApi
    {
        private readonly Dictionary<ushort, double> _cmdPos = new();
        private readonly Dictionary<ushort, double> _encPos = new();
        public readonly Dictionary<ushort, double> Equiv = new();
        public readonly Dictionary<ushort, ushort> PulseOutMode = new();
        public readonly Dictionary<ushort, ushort> CounterInMode = new();
        public readonly Dictionary<ushort, (ushort Enable, double N, double P)> SoftLimit = new();
        public readonly Dictionary<ushort, (ushort Enable, ushort Logic, ushort Mode)> ElMode = new();
        public readonly Dictionary<ushort, (ushort Enable, ushort Logic)> EmgMode = new();
        public readonly Dictionary<ushort, double> SProfile = new();
        public readonly Dictionary<ushort, (ushort Dir, double Vel, ushort Mode, ushort Ez)> Homing = new();
        public readonly Dictionary<ushort, ushort> HomePinLogic = new();
        private readonly Dictionary<ushort, bool> _inBits = new();
        private readonly Dictionary<ushort, bool> _outBits = new();
        private readonly Dictionary<int, double> _adValues = new();

        public short dmc_board_init() => 1; // 返回卡数量
        public short dmc_board_close() => 0;
        public short dmc_get_CardInfList(ref ushort cardNum, uint[] cardTypeList, ushort[] cardIdList)
        {
            cardNum = 1;
            if (cardTypeList.Length > 0) cardTypeList[0] = 0;
            if (cardIdList.Length > 0) cardIdList[0] = 0;
            return 0;
        }
        public short dmc_get_card_version(ushort cardNo, ref uint version) { version = 0x02040007; return 0; }
        public short dmc_get_card_lib_version(ref uint libVer) { libVer = 0x02040007; return 0; }

        public short dmc_set_equiv(ushort cardNo, ushort axis, double equiv) { Equiv[axis] = equiv; return 0; }
        public short dmc_set_pulse_outmode(ushort cardNo, ushort axis, ushort outmode) { PulseOutMode[axis] = outmode; return 0; }
        public short dmc_set_counter_inmode(ushort cardNo, ushort axis, ushort mode) { CounterInMode[axis] = mode; return 0; }
        public short dmc_set_el_mode(ushort cardNo, ushort axis, ushort elEnable, ushort elLogic, ushort elMode) { ElMode[axis] = (elEnable, elLogic, elMode); return 0; }
        public short dmc_set_emg_mode(ushort cardNo, ushort axis, ushort enable, ushort emgLogic) { EmgMode[axis] = (enable, emgLogic); return 0; }
        public short dmc_set_softlimit_unit(ushort cardNo, ushort axis, ushort enable, ushort sourceSel, ushort slAction, double nLimit, double pLimit) { SoftLimit[axis] = (enable, nLimit, pLimit); return 0; }
        public short dmc_get_softlimit_unit(ushort cardNo, ushort axis, ref ushort enable, ref ushort sourceSel, ref ushort slAction, ref double nLimit, ref double pLimit) => 0;
        public short dmc_set_dec_stop_time(ushort cardNo, ushort axis, double stopTime) => 0;
        public short dmc_set_s_profile(ushort cardNo, ushort axis, ushort sMode, double sPara) { SProfile[axis] = sPara; return 0; }

        public short dmc_set_profile_unit(ushort cardNo, ushort axis, double minVel, double maxVel, double tAcc, double tDec, double stopVel) => 0;
        public short dmc_get_profile_unit(ushort cardNo, ushort axis, ref double minVel, ref double maxVel, ref double tAcc, ref double tDec, ref double stopVel) { minVel = 0; maxVel = 100; tAcc = 0.1; tDec = 0.1; stopVel = 0; return 0; }
        public short dmc_pmove_unit(ushort cardNo, ushort axis, double dist, ushort posiMode) { _cmdPos[axis] = posiMode == 1 ? dist : GetCmdPos(axis) + dist; _encPos[axis] = _cmdPos[axis]; return 0; }
        public short dmc_vmove(ushort cardNo, ushort axis, ushort dir) => 0;
        public short dmc_stop(ushort cardNo, ushort axis, ushort stopMode) => 0;
        public short dmc_emg_stop(ushort cardNo) => 0;
        public bool Busy { get; set; }
        public short dmc_check_done(ushort cardNo, ushort axis) => Busy ? (short)0 : (short)1;

        public short dmc_set_home_pin_logic(ushort cardNo, ushort axis, ushort orgLogic, double filter) { HomePinLogic[axis] = orgLogic; return 0; }
        public short dmc_set_homemode(ushort cardNo, ushort axis, ushort homeDir, double vel, ushort mode, ushort ezCount) { Homing[axis] = (homeDir, vel, mode, ezCount); return 0; }
        public short dmc_home_move(ushort cardNo, ushort axis) { _cmdPos[axis] = 0; _encPos[axis] = 0; return 0; }
        public short dmc_get_home_result(ushort cardNo, ushort axis, ref ushort state) { state = 1; return 0; }

        public short dmc_get_position_unit(ushort cardNo, ushort axis, ref double pos) { pos = GetCmdPos(axis); return 0; }
        public short dmc_get_target_position_unit(ushort cardNo, ushort axis, ref double pos) { pos = GetCmdPos(axis); return 0; }
        public short dmc_get_encoder_unit(ushort cardNo, ushort axis, ref double pos) { pos = GetEncPos(axis); return 0; }
        public short dmc_set_position_unit(ushort cardNo, ushort axis, double pos) { _cmdPos[axis] = pos; return 0; }
        public short dmc_set_encoder_unit(ushort cardNo, ushort axis, double pos) { _encPos[axis] = pos; return 0; }
        public short dmc_read_current_speed_unit(ushort cardNo, ushort axis, ref double speed) { speed = 0; return 0; }
        public uint dmc_axis_io_status(ushort cardNo, ushort axis) => 0;
        public short dmc_clear_stop_reason(ushort cardNo, ushort axis) => 0;

        public short dmc_set_vector_profile_unit(ushort cardNo, ushort crd, double minVel, double maxVel, double tAcc, double tDec, double stopVel) => 0;
        public short dmc_line_unit(ushort cardNo, ushort crd, ushort axisNum, ushort[] axisList, double[] targetPos, ushort posiMode) => 0;

        public short dmc_read_inbit(ushort cardNo, ushort bitno) => (short)(_inBits.TryGetValue(bitno, out var b) && b ? 1 : 0);
        public short dmc_read_outbit(ushort cardNo, ushort bitno) => (short)(_outBits.TryGetValue(bitno, out var b) && b ? 1 : 0);
        public short dmc_write_outbit(ushort cardNo, ushort bitno, ushort onOff) { _outBits[bitno] = onOff != 0; return 0; }
        public uint dmc_read_inport(ushort cardNo, ushort portno) => 0;
        public uint dmc_read_outport(ushort cardNo, ushort portno) => 0;
        public short dmc_get_ad_input(ushort cardNo, ushort channel, ref double voltage) { voltage = _adValues.TryGetValue(channel, out var v) ? v : 0; return 0; }

        public short nmc_set_connect_state(ushort cardNo, ushort nodeNum, ushort state, ushort baud) => 0;
        public short nmc_get_connect_state(ushort cardNo, ref ushort nodeNum, ref ushort state) { nodeNum = 1; state = 1; return 0; }
        public short nmc_read_inbit(ushort cardNo, ushort nodeId, ushort ioBit, ref ushort ioValue) { ioValue = 0; return 0; }
        public short nmc_write_outbit(ushort cardNo, ushort nodeId, ushort ioBit, ushort ioValue) => 0;
        public short nmc_read_inport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue) { ioValue = 0; return 0; }
        public short nmc_read_outport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue) { ioValue = 0; return 0; }
        public short nmc_get_ad_input(ushort cardNo, ushort nodeId, ushort channel, ref double value) { value = 0; return 0; }
        public short nmc_set_ad_mode(ushort cardNo, ushort nodeId, ushort channel, ushort mode, uint bufferNums) => 0;

        public void SetInputBit(ushort bitno, bool value) => _inBits[bitno] = value;
        public bool GetOutputBit(ushort bitno) => _outBits.TryGetValue(bitno, out var b) && b;
        public void SetAdValue(int channel, double value) => _adValues[channel] = value;
        private double GetCmdPos(ushort axis) => _cmdPos.TryGetValue(axis, out var p) ? p : 0;
        private double GetEncPos(ushort axis) => _encPos.TryGetValue(axis, out var p) ? p : 0;
    }
}

