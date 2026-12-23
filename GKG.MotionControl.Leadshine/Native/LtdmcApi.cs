using System.Runtime.InteropServices;

namespace GKG.ElectronicControl.Leadshine.Native
{
    /// <summary>
    /// LTDMC.dll P/Invoke 实现（x64，StdCall）。
    /// 说明：函数名与雷赛官方 DMC3000 例程 LTDMC.cs 保持一致，未列出的函数按需再补。
    /// </summary>
    internal sealed class LtdmcApi : ILtdmcApi
    {
        private const string Dll = "LTDMC.dll";

        [DllImport(Dll, EntryPoint = "dmc_board_init", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_board_init();

        [DllImport(Dll, EntryPoint = "dmc_board_close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_board_close();

        [DllImport(Dll, EntryPoint = "dmc_get_CardInfList", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_CardInfList(ref ushort cardNum, uint[] cardTypeList, ushort[] cardIdList);

        [DllImport(Dll, EntryPoint = "dmc_get_card_version", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_card_version(ushort cardNo, ref uint version);

        [DllImport(Dll, EntryPoint = "dmc_get_card_lib_version", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_card_lib_version(ref uint libVer);

        [DllImport(Dll, EntryPoint = "dmc_set_equiv", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_equiv(ushort cardNo, ushort axis, double equiv);

        [DllImport(Dll, EntryPoint = "dmc_set_pulse_outmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_pulse_outmode(ushort cardNo, ushort axis, ushort outmode);

        [DllImport(Dll, EntryPoint = "dmc_set_counter_inmode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_counter_inmode(ushort cardNo, ushort axis, ushort mode);

        [DllImport(Dll, EntryPoint = "dmc_set_el_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_el_mode(ushort cardNo, ushort axis, ushort elEnable, ushort elLogic, ushort elMode);

        [DllImport(Dll, EntryPoint = "dmc_set_emg_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_emg_mode(ushort cardNo, ushort axis, ushort enable, ushort emgLogic);

        [DllImport(Dll, EntryPoint = "dmc_set_softlimit_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_softlimit_unit(ushort cardNo, ushort axis, ushort enable, ushort sourceSel, ushort slAction, double nLimit, double pLimit);

        [DllImport(Dll, EntryPoint = "dmc_get_softlimit_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_softlimit_unit(ushort cardNo, ushort axis, ref ushort enable, ref ushort sourceSel, ref ushort slAction, ref double nLimit, ref double pLimit);

        [DllImport(Dll, EntryPoint = "dmc_set_dec_stop_time", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_dec_stop_time(ushort cardNo, ushort axis, double stopTime);

        [DllImport(Dll, EntryPoint = "dmc_set_s_profile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_s_profile(ushort cardNo, ushort axis, ushort sMode, double sPara);

        [DllImport(Dll, EntryPoint = "dmc_set_profile_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_profile_unit(ushort cardNo, ushort axis, double minVel, double maxVel, double tAcc, double tDec, double stopVel);

        [DllImport(Dll, EntryPoint = "dmc_get_profile_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_profile_unit(ushort cardNo, ushort axis, ref double minVel, ref double maxVel, ref double tAcc, ref double tDec, ref double stopVel);

        [DllImport(Dll, EntryPoint = "dmc_pmove_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_pmove_unit(ushort cardNo, ushort axis, double dist, ushort posiMode);

        [DllImport(Dll, EntryPoint = "dmc_vmove", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_vmove(ushort cardNo, ushort axis, ushort dir);

        [DllImport(Dll, EntryPoint = "dmc_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_stop(ushort cardNo, ushort axis, ushort stopMode);

        [DllImport(Dll, EntryPoint = "dmc_emg_stop", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_emg_stop(ushort cardNo);

        [DllImport(Dll, EntryPoint = "dmc_check_done", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_check_done(ushort cardNo, ushort axis);

        [DllImport(Dll, EntryPoint = "dmc_set_home_pin_logic", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_home_pin_logic(ushort cardNo, ushort axis, ushort orgLogic, double filter);

        [DllImport(Dll, EntryPoint = "dmc_set_homemode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_homemode(ushort cardNo, ushort axis, ushort homeDir, double vel, ushort mode, ushort ezCount);

        [DllImport(Dll, EntryPoint = "dmc_home_move", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_home_move(ushort cardNo, ushort axis);

        [DllImport(Dll, EntryPoint = "dmc_get_home_result", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_home_result(ushort cardNo, ushort axis, ref ushort state);

        [DllImport(Dll, EntryPoint = "dmc_get_position_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_position_unit(ushort cardNo, ushort axis, ref double pos);

        [DllImport(Dll, EntryPoint = "dmc_get_target_position_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_target_position_unit(ushort cardNo, ushort axis, ref double pos);

        [DllImport(Dll, EntryPoint = "dmc_get_encoder_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_encoder_unit(ushort cardNo, ushort axis, ref double pos);

        [DllImport(Dll, EntryPoint = "dmc_set_position_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_position_unit(ushort cardNo, ushort axis, double pos);

        [DllImport(Dll, EntryPoint = "dmc_set_encoder_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_encoder_unit(ushort cardNo, ushort axis, double pos);

        [DllImport(Dll, EntryPoint = "dmc_read_current_speed_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_read_current_speed_unit(ushort cardNo, ushort axis, ref double speed);

        [DllImport(Dll, EntryPoint = "dmc_axis_io_status", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern uint dmc_axis_io_status(ushort cardNo, ushort axis);

        [DllImport(Dll, EntryPoint = "dmc_clear_stop_reason", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_clear_stop_reason(ushort cardNo, ushort axis);

        [DllImport(Dll, EntryPoint = "dmc_set_vector_profile_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_set_vector_profile_unit(ushort cardNo, ushort crd, double minVel, double maxVel, double tAcc, double tDec, double stopVel);

        [DllImport(Dll, EntryPoint = "dmc_line_unit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_line_unit(ushort cardNo, ushort crd, ushort axisNum, ushort[] axisList, double[] targetPos, ushort posiMode);

        [DllImport(Dll, EntryPoint = "dmc_read_inbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_read_inbit(ushort cardNo, ushort bitno);

        [DllImport(Dll, EntryPoint = "dmc_read_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_read_outbit(ushort cardNo, ushort bitno);

        [DllImport(Dll, EntryPoint = "dmc_write_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_write_outbit(ushort cardNo, ushort bitno, ushort onOff);

        [DllImport(Dll, EntryPoint = "dmc_read_inport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern uint dmc_read_inport(ushort cardNo, ushort portno);

        [DllImport(Dll, EntryPoint = "dmc_read_outport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern uint dmc_read_outport(ushort cardNo, ushort portno);

        [DllImport(Dll, EntryPoint = "dmc_get_ad_input", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_get_ad_input(ushort cardNo, ushort channel, ref double voltage);

        [DllImport(Dll, EntryPoint = "nmc_set_connect_state", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_set_connect_state(ushort cardNo, ushort nodeNum, ushort state, ushort baud);

        [DllImport(Dll, EntryPoint = "nmc_get_connect_state", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_get_connect_state(ushort cardNo, ref ushort nodeNum, ref ushort state);

        [DllImport(Dll, EntryPoint = "nmc_read_inbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_read_inbit(ushort cardNo, ushort nodeId, ushort ioBit, ref ushort ioValue);

        [DllImport(Dll, EntryPoint = "nmc_write_outbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_write_outbit(ushort cardNo, ushort nodeId, ushort ioBit, ushort ioValue);

        [DllImport(Dll, EntryPoint = "nmc_read_inport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_read_inport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue);

        [DllImport(Dll, EntryPoint = "nmc_read_outport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_read_outport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue);

        [DllImport(Dll, EntryPoint = "nmc_get_ad_input", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_get_ad_input(ushort cardNo, ushort nodeId, ushort channel, ref double value);

        [DllImport(Dll, EntryPoint = "nmc_set_ad_mode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short nmc_set_ad_mode(ushort cardNo, ushort nodeId, ushort channel, ushort mode, uint bufferNums);

        // ===== ILtdmcApi 显式实现（转发到静态导入） =====
        short ILtdmcApi.dmc_board_init() => dmc_board_init();
        short ILtdmcApi.dmc_board_close() => dmc_board_close();
        short ILtdmcApi.dmc_get_CardInfList(ref ushort cardNum, uint[] cardTypeList, ushort[] cardIdList) => dmc_get_CardInfList(ref cardNum, cardTypeList, cardIdList);
        short ILtdmcApi.dmc_get_card_version(ushort cardNo, ref uint version) => dmc_get_card_version(cardNo, ref version);
        short ILtdmcApi.dmc_get_card_lib_version(ref uint libVer) => dmc_get_card_lib_version(ref libVer);
        short ILtdmcApi.dmc_set_equiv(ushort cardNo, ushort axis, double equiv) => dmc_set_equiv(cardNo, axis, equiv);
        short ILtdmcApi.dmc_set_pulse_outmode(ushort cardNo, ushort axis, ushort outmode) => dmc_set_pulse_outmode(cardNo, axis, outmode);
        short ILtdmcApi.dmc_set_counter_inmode(ushort cardNo, ushort axis, ushort mode) => dmc_set_counter_inmode(cardNo, axis, mode);
        short ILtdmcApi.dmc_set_el_mode(ushort cardNo, ushort axis, ushort elEnable, ushort elLogic, ushort elMode) => dmc_set_el_mode(cardNo, axis, elEnable, elLogic, elMode);
        short ILtdmcApi.dmc_set_emg_mode(ushort cardNo, ushort axis, ushort enable, ushort emgLogic) => dmc_set_emg_mode(cardNo, axis, enable, emgLogic);
        short ILtdmcApi.dmc_set_softlimit_unit(ushort cardNo, ushort axis, ushort enable, ushort sourceSel, ushort slAction, double nLimit, double pLimit) => dmc_set_softlimit_unit(cardNo, axis, enable, sourceSel, slAction, nLimit, pLimit);
        short ILtdmcApi.dmc_get_softlimit_unit(ushort cardNo, ushort axis, ref ushort enable, ref ushort sourceSel, ref ushort slAction, ref double nLimit, ref double pLimit) => dmc_get_softlimit_unit(cardNo, axis, ref enable, ref sourceSel, ref slAction, ref nLimit, ref pLimit);
        short ILtdmcApi.dmc_set_dec_stop_time(ushort cardNo, ushort axis, double stopTime) => dmc_set_dec_stop_time(cardNo, axis, stopTime);
        short ILtdmcApi.dmc_set_s_profile(ushort cardNo, ushort axis, ushort sMode, double sPara) => dmc_set_s_profile(cardNo, axis, sMode, sPara);
        short ILtdmcApi.dmc_set_profile_unit(ushort cardNo, ushort axis, double minVel, double maxVel, double tAcc, double tDec, double stopVel) => dmc_set_profile_unit(cardNo, axis, minVel, maxVel, tAcc, tDec, stopVel);
        short ILtdmcApi.dmc_get_profile_unit(ushort cardNo, ushort axis, ref double minVel, ref double maxVel, ref double tAcc, ref double tDec, ref double stopVel) => dmc_get_profile_unit(cardNo, axis, ref minVel, ref maxVel, ref tAcc, ref tDec, ref stopVel);
        short ILtdmcApi.dmc_pmove_unit(ushort cardNo, ushort axis, double dist, ushort posiMode) => dmc_pmove_unit(cardNo, axis, dist, posiMode);
        short ILtdmcApi.dmc_vmove(ushort cardNo, ushort axis, ushort dir) => dmc_vmove(cardNo, axis, dir);
        short ILtdmcApi.dmc_stop(ushort cardNo, ushort axis, ushort stopMode) => dmc_stop(cardNo, axis, stopMode);
        short ILtdmcApi.dmc_emg_stop(ushort cardNo) => dmc_emg_stop(cardNo);
        short ILtdmcApi.dmc_check_done(ushort cardNo, ushort axis) => dmc_check_done(cardNo, axis);
        short ILtdmcApi.dmc_set_home_pin_logic(ushort cardNo, ushort axis, ushort orgLogic, double filter) => dmc_set_home_pin_logic(cardNo, axis, orgLogic, filter);
        short ILtdmcApi.dmc_set_homemode(ushort cardNo, ushort axis, ushort homeDir, double vel, ushort mode, ushort ezCount) => dmc_set_homemode(cardNo, axis, homeDir, vel, mode, ezCount);
        short ILtdmcApi.dmc_home_move(ushort cardNo, ushort axis) => dmc_home_move(cardNo, axis);
        short ILtdmcApi.dmc_get_home_result(ushort cardNo, ushort axis, ref ushort state) => dmc_get_home_result(cardNo, axis, ref state);
        short ILtdmcApi.dmc_get_position_unit(ushort cardNo, ushort axis, ref double pos) => dmc_get_position_unit(cardNo, axis, ref pos);
        short ILtdmcApi.dmc_get_target_position_unit(ushort cardNo, ushort axis, ref double pos) => dmc_get_target_position_unit(cardNo, axis, ref pos);
        short ILtdmcApi.dmc_get_encoder_unit(ushort cardNo, ushort axis, ref double pos) => dmc_get_encoder_unit(cardNo, axis, ref pos);
        short ILtdmcApi.dmc_set_position_unit(ushort cardNo, ushort axis, double pos) => dmc_set_position_unit(cardNo, axis, pos);
        short ILtdmcApi.dmc_set_encoder_unit(ushort cardNo, ushort axis, double pos) => dmc_set_encoder_unit(cardNo, axis, pos);
        short ILtdmcApi.dmc_read_current_speed_unit(ushort cardNo, ushort axis, ref double speed) => dmc_read_current_speed_unit(cardNo, axis, ref speed);
        uint ILtdmcApi.dmc_axis_io_status(ushort cardNo, ushort axis) => dmc_axis_io_status(cardNo, axis);
        short ILtdmcApi.dmc_clear_stop_reason(ushort cardNo, ushort axis) => dmc_clear_stop_reason(cardNo, axis);
        short ILtdmcApi.dmc_set_vector_profile_unit(ushort cardNo, ushort crd, double minVel, double maxVel, double tAcc, double tDec, double stopVel) => dmc_set_vector_profile_unit(cardNo, crd, minVel, maxVel, tAcc, tDec, stopVel);
        short ILtdmcApi.dmc_line_unit(ushort cardNo, ushort crd, ushort axisNum, ushort[] axisList, double[] targetPos, ushort posiMode) => dmc_line_unit(cardNo, crd, axisNum, axisList, targetPos, posiMode);
        short ILtdmcApi.dmc_read_inbit(ushort cardNo, ushort bitno) => dmc_read_inbit(cardNo, bitno);
        short ILtdmcApi.dmc_read_outbit(ushort cardNo, ushort bitno) => dmc_read_outbit(cardNo, bitno);
        short ILtdmcApi.dmc_write_outbit(ushort cardNo, ushort bitno, ushort onOff) => dmc_write_outbit(cardNo, bitno, onOff);
        uint ILtdmcApi.dmc_read_inport(ushort cardNo, ushort portno) => dmc_read_inport(cardNo, portno);
        uint ILtdmcApi.dmc_read_outport(ushort cardNo, ushort portno) => dmc_read_outport(cardNo, portno);
        short ILtdmcApi.dmc_get_ad_input(ushort cardNo, ushort channel, ref double voltage) => dmc_get_ad_input(cardNo, channel, ref voltage);
        short ILtdmcApi.nmc_set_connect_state(ushort cardNo, ushort nodeNum, ushort state, ushort baud) => nmc_set_connect_state(cardNo, nodeNum, state, baud);
        short ILtdmcApi.nmc_get_connect_state(ushort cardNo, ref ushort nodeNum, ref ushort state) => nmc_get_connect_state(cardNo, ref nodeNum, ref state);
        short ILtdmcApi.nmc_read_inbit(ushort cardNo, ushort nodeId, ushort ioBit, ref ushort ioValue) => nmc_read_inbit(cardNo, nodeId, ioBit, ref ioValue);
        short ILtdmcApi.nmc_write_outbit(ushort cardNo, ushort nodeId, ushort ioBit, ushort ioValue) => nmc_write_outbit(cardNo, nodeId, ioBit, ioValue);
        short ILtdmcApi.nmc_read_inport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue) => nmc_read_inport(cardNo, nodeId, portNo, ref ioValue);
        short ILtdmcApi.nmc_read_outport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue) => nmc_read_outport(cardNo, nodeId, portNo, ref ioValue);
        short ILtdmcApi.nmc_get_ad_input(ushort cardNo, ushort nodeId, ushort channel, ref double value) => nmc_get_ad_input(cardNo, nodeId, channel, ref value);
        short ILtdmcApi.nmc_set_ad_mode(ushort cardNo, ushort nodeId, ushort channel, ushort mode, uint bufferNums) => nmc_set_ad_mode(cardNo, nodeId, channel, mode, bufferNums);
    }
}
