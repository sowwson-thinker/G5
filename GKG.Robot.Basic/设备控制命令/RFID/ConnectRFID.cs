using GKG.ElectronicControl;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// RFID 读头连接指令：由功能头经执行器下发，设备会话按读头地址建立连接并确认在线，已有连接探测失败时重连。
    /// 功能头不直接访问串口实例或连接生命周期。
    /// </summary>
    internal class ConnectRFID : RFIDControlCmdBase, IDevControlCmd
    {
        public ConnectRFID(RFIDReaderSession readerSession) : base(readerSession)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.ConnectRFID;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            ConnectRFID_Param request = RequireParam<ConnectRFID_Param>(
                param,
                DevControlCmdIDs.ConnectRFID);
            bool success = ReaderSession.TestConnection(request.DeviceAddress, out string errorMessage);
            return new ConnectRFID_Response(success, errorMessage);
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
