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
    /// RFID 标签内存写入指令：将原始字节写入请求的寄存器区域。
    /// 串口由电气管理创建、连接和销毁，继承通用串口类的 RFIDReaderDevice 绑定会话，本指令只携带设备地址、寄存器区域和原始字节。
    /// 驱动会校验字节数与寄存器数量匹配，并在数据较长时分批写入；写入失败时标签可能已被部分写入。
    /// </summary>
    internal class WriteRFID : RFIDControlCmdBase, IDevControlCmd
    {
        public WriteRFID(RFIDReaderSession readerSession) : base(readerSession)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.WriteRFID;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            WriteRFID_Param writeRFIDParam = RequireParam<WriteRFID_Param>(param, DevControlCmdIDs.WriteRFID);

            ReaderSession.Write(
                writeRFIDParam.DeviceAddress,
                writeRFIDParam.StartRegisterAddress,
                writeRFIDParam.RegisterCount,
                writeRFIDParam.Data);

            return new WriteRFID_Response();
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
