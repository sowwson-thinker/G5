using System;

namespace GKG.ElectronicControl.Leadshine.Native
{
    /// <summary>
    /// 雷赛 LTDMC 原生接口抽象（P1 骨架：仅列驱动会用到的函数）。
    /// 抽接口的目的：无卡时可注入 <see cref="MockLtdmcApi"/> 做单元测试。
    /// </summary>
    public interface ILtdmcApi
    {
        // ---- 板卡 ----
        short dmc_board_init();
        short dmc_board_close();
        short dmc_get_CardInfList(ref ushort cardNum, uint[] cardTypeList, ushort[] cardIdList);
        short dmc_get_card_version(ushort cardNo, ref uint version);
        short dmc_get_card_lib_version(ref uint libVer);

        // ---- 轴参数 ----
        short dmc_set_equiv(ushort cardNo, ushort axis, double equiv);
        short dmc_set_pulse_outmode(ushort cardNo, ushort axis, ushort outmode);
        short dmc_set_counter_inmode(ushort cardNo, ushort axis, ushort mode);
        short dmc_set_el_mode(ushort cardNo, ushort axis, ushort elEnable, ushort elLogic, ushort elMode);
        short dmc_set_emg_mode(ushort cardNo, ushort axis, ushort enable, ushort emgLogic);
        short dmc_set_softlimit_unit(ushort cardNo, ushort axis, ushort enable, ushort sourceSel, ushort slAction, double nLimit, double pLimit);
        short dmc_get_softlimit_unit(ushort cardNo, ushort axis, ref ushort enable, ref ushort sourceSel, ref ushort slAction, ref double nLimit, ref double pLimit);
        short dmc_set_dec_stop_time(ushort cardNo, ushort axis, double stopTime);
        short dmc_set_s_profile(ushort cardNo, ushort axis, ushort sMode, double sPara);

        // ---- 单轴运动 ----
        short dmc_set_profile_unit(ushort cardNo, ushort axis, double minVel, double maxVel, double tAcc, double tDec, double stopVel);
        short dmc_get_profile_unit(ushort cardNo, ushort axis, ref double minVel, ref double maxVel, ref double tAcc, ref double tDec, ref double stopVel);
        short dmc_pmove_unit(ushort cardNo, ushort axis, double dist, ushort posiMode);
        short dmc_vmove(ushort cardNo, ushort axis, ushort dir);
        short dmc_stop(ushort cardNo, ushort axis, ushort stopMode);
        short dmc_emg_stop(ushort cardNo);
        short dmc_check_done(ushort cardNo, ushort axis);

        // ---- 回零 ----
        short dmc_set_home_pin_logic(ushort cardNo, ushort axis, ushort orgLogic, double filter);
        short dmc_set_homemode(ushort cardNo, ushort axis, ushort homeDir, double vel, ushort mode, ushort ezCount);
        short dmc_home_move(ushort cardNo, ushort axis);
        short dmc_get_home_result(ushort cardNo, ushort axis, ref ushort state);

        // ---- 位置 / 状态 ----
        short dmc_get_position_unit(ushort cardNo, ushort axis, ref double pos);
        short dmc_get_target_position_unit(ushort cardNo, ushort axis, ref double pos);
        short dmc_get_encoder_unit(ushort cardNo, ushort axis, ref double pos);
        short dmc_set_position_unit(ushort cardNo, ushort axis, double pos);
        short dmc_set_encoder_unit(ushort cardNo, ushort axis, double pos);
        short dmc_read_current_speed_unit(ushort cardNo, ushort axis, ref double speed);
        uint dmc_axis_io_status(ushort cardNo, ushort axis);
        short dmc_clear_stop_reason(ushort cardNo, ushort axis);

        // ---- 插补 ----
        short dmc_set_vector_profile_unit(ushort cardNo, ushort crd, double minVel, double maxVel, double tAcc, double tDec, double stopVel);
        short dmc_line_unit(ushort cardNo, ushort crd, ushort axisNum, ushort[] axisList, double[] targetPos, ushort posiMode);

        // ---- 本地 IO / AD ----
        short dmc_read_inbit(ushort cardNo, ushort bitno);
        short dmc_read_outbit(ushort cardNo, ushort bitno);
        short dmc_write_outbit(ushort cardNo, ushort bitno, ushort onOff);
        uint dmc_read_inport(ushort cardNo, ushort portno);
        uint dmc_read_outport(ushort cardNo, ushort portno);
        short dmc_get_ad_input(ushort cardNo, ushort channel, ref double voltage);

        // ---- CAN 扩展模块（nmc）----
        short nmc_set_connect_state(ushort cardNo, ushort nodeNum, ushort state, ushort baud);
        short nmc_get_connect_state(ushort cardNo, ref ushort nodeNum, ref ushort state);
        short nmc_read_inbit(ushort cardNo, ushort nodeId, ushort ioBit, ref ushort ioValue);
        short nmc_write_outbit(ushort cardNo, ushort nodeId, ushort ioBit, ushort ioValue);
        short nmc_read_inport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue);
        short nmc_read_outport(ushort cardNo, ushort nodeId, ushort portNo, ref uint ioValue);
        short nmc_get_ad_input(ushort cardNo, ushort nodeId, ushort channel, ref double value);
        short nmc_set_ad_mode(ushort cardNo, ushort nodeId, ushort channel, ushort mode, uint bufferNums);
    }
}
