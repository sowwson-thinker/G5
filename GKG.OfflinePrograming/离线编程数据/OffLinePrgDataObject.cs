namespace GKG
{
    /// <summary>
    /// 离线编程数据对象
    /// 对应 V2：离线编程工具 / 离线编程数据对象
    /// 由「与设备型号无关的离线编程数据」和「与设备型号相关的设备配方参数数据」两部分组成
    /// </summary>
    public class OffLinePrgDataObject
    {
        /// <summary>
        /// 离线编程数据（与设备型号无关）
        /// </summary>
        public OffLinePrgData OffLinePrgData { get; set; } = new OffLinePrgData();

        /// <summary>
        /// 设备配方参数数据（与设备型号相关）
        /// </summary>
        public DeviceRecipeParamData DeviceRecipeParamData { get; set; } = new DeviceRecipeParamData();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static OffLinePrgDataObject FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<OffLinePrgDataObject>(json);
        }

        public static OffLinePrgDataObject FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<OffLinePrgDataObject>(data);
        }
    }
}
