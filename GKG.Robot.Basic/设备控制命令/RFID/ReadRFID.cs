using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using System;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// RFID 标签内存读取指令：按请求的寄存器区域读取原始字节。
    /// 串口由电气管理创建、连接和销毁，继承通用串口类的 RFIDReaderDevice 绑定会话，本指令只携带设备地址和寄存器区域；
    /// 操作时的按需连接、重连及超过单次请求上限时的分批读取由 RFIDReaderSession 和思古读头驱动处理。
    /// </summary>
    internal class ReadRFID : RFIDControlCmdBase, IDevControlCmd
    {
        public ReadRFID(RFIDReaderSession readerSession) : base(readerSession)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.ReadRFID;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            ReadRFID_Param readRFIDParam = RequireParam<ReadRFID_Param>(param, DevControlCmdIDs.ReadRFID);

            byte[] data = ReaderSession.Read(
                readRFIDParam.DeviceAddress,
                readRFIDParam.StartRegisterAddress,
                readRFIDParam.RegisterCount);

            return new ReadRFID_Response(data);
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
