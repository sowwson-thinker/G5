namespace GKG.Robot
{
    /// <summary>
    /// 串口设备类型标识。用于调用方告诉电气管理应创建哪种具体串口实现；
    /// 通用串口类 <see cref="SerialPortRobot"/> 不依赖这些类型。
    /// </summary>
    public static class SerialPortDeviceTypes
    {
        /// <summary>
        /// RFID 读头设备类型；对应实现为 GKG.Robot.Basic 中的 RFIDReaderDevice。
        /// </summary>
        public const string RFIDReader = "RFIDReader";
    }
}
