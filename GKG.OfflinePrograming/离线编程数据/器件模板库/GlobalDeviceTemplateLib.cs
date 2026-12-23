namespace GKG
{
    /// <summary>
    /// 全局器件模板库
    /// 对应 V2：离线编程工具 / 全局器件模板库
    /// 与配方无关，供所有配方共用
    /// </summary>
    public class GlobalDeviceTemplateLib
    {
        /// <summary>
        /// 模板管理节点
        /// </summary>
        public DeviceTypeTemplateManagement TemplateManagement { get; set; } = new DeviceTypeTemplateManagement();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static GlobalDeviceTemplateLib FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<GlobalDeviceTemplateLib>(json);
        }

        public static GlobalDeviceTemplateLib FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<GlobalDeviceTemplateLib>(data);
        }
    }

    /// <summary>
    /// 器件类型模板管理节点
    /// </summary>
    public class DeviceTypeTemplateManagement
    {
        /// <summary>
        /// 器件类型模板列表
        /// </summary>
        public DeviceTypeTemplateList Templates { get; set; } = new DeviceTypeTemplateList();

        /// <summary>
        /// 按器件类型ID查找器件类型模板
        /// </summary>
        /// <param name="deviceTypeId">器件类型ID</param>
        /// <returns>找到的器件类型模板，未找到返回 null</returns>
        public DeviceTypeTemplate Find(DeviceTypeID deviceTypeId)
        {
            return this.Templates.Find(deviceTypeId);
        }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DeviceTypeTemplateManagement FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DeviceTypeTemplateManagement>(json);
        }

        public static DeviceTypeTemplateManagement FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DeviceTypeTemplateManagement>(data);
        }
    }

    /// <summary>
    /// 离线编程数据内的器件类型模板库
    /// 对应 V2：离线编程数据 / 器件类型模板库
    /// </summary>
    public class DeviceTemplateLib
    {
        /// <summary>
        /// 器件类型模板列表
        /// </summary>
        public DeviceTypeTemplateList Templates { get; set; } = new DeviceTypeTemplateList();

        /// <summary>
        /// 按器件类型ID查找器件类型模板
        /// </summary>
        /// <param name="deviceTypeId">器件类型ID</param>
        /// <returns>找到的器件类型模板，未找到返回 null</returns>
        public DeviceTypeTemplate Find(DeviceTypeID deviceTypeId)
        {
            return this.Templates.Find(deviceTypeId);
        }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DeviceTemplateLib FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DeviceTemplateLib>(json);
        }

        public static DeviceTemplateLib FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DeviceTemplateLib>(data);
        }
    }
}
