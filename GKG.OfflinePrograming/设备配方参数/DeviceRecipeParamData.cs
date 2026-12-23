namespace GKG
{
    /// <summary>
    /// 设备配方参数数据（与设备型号相关）
    /// 对应 V2：离线编程数据对象 / 设备配方参数数据
    /// </summary>
    public class DeviceRecipeParamData
    {
        /// <summary>
        /// 配方类型ID
        /// </summary>
        public RecipeTypeID RecipeTypeId { get; set; }

        /// <summary>
        /// 设备类型配方参数列表（按设备型号区分）
        /// </summary>
        public DeviceTypeRecipeParamList DeviceTypeRecipeParams { get; set; } = new DeviceTypeRecipeParamList();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DeviceRecipeParamData FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DeviceRecipeParamData>(json);
        }

        public static DeviceRecipeParamData FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DeviceRecipeParamData>(data);
        }
    }

    /// <summary>
    /// 设备类型配方参数（某设备型号下的一套配方参数）
    /// </summary>
    public class DeviceTypeRecipeParam
    {
        /// <summary>
        /// 设备型号ID
        /// </summary>
        public string DeviceModelId { get; set; } = "";

        /// <summary>
        /// 设备配方参数
        /// </summary>
        public DevRecipeParam DevRecipeParam { get; set; } = new DevRecipeParam();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DeviceTypeRecipeParam FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DeviceTypeRecipeParam>(json);
        }

        public static DeviceTypeRecipeParam FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DeviceTypeRecipeParam>(data);
        }
    }

    /// <summary>
    /// 设备类型配方参数列表
    /// </summary>
    public class DeviceTypeRecipeParamList : List<DeviceTypeRecipeParam>
    {
        /// <summary>
        /// 按设备型号ID取设备配方参数
        /// </summary>
        /// <param name="deviceModelId">设备型号ID</param>
        /// <returns>找到的设备类型配方参数，未找到返回 null</returns>
        public DeviceTypeRecipeParam Find(string deviceModelId)
        {
            return this.Find((x) => { return x.DeviceModelId == deviceModelId; });
        }
    }

    /// <summary>
    /// 物理功能头
    /// 对应 V2：设备配方参数 / 物理功能头列表 / 物理功能头
    /// </summary>
    public class PhysicalFuncHead
    {
        /// <summary>
        /// 所属轨迹布尔表达式
        /// 满足轨迹表达式计算结果条件的轨迹才会由本功能头加工，
        /// 表达式的变量为轨迹属性ID；为空表示所有的轨迹
        /// </summary>
        public string TrajBoolExpression { get; set; } = "";

        /// <summary>
        /// 所属逻辑功能头组ID列表
        /// </summary>
        public List<GroupID> LogicFuncHeadGroupIds { get; set; } = new List<GroupID>();
    }

    /// <summary>
    /// 物理功能头列表
    /// </summary>
    public class PhysicalFuncHeadList : List<PhysicalFuncHead>
    {
    }

    /// <summary>
    /// 物理相机
    /// 对应 V2：设备配方参数 / 物理相机列表 / 物理相机
    /// </summary>
    public class PhysicalCamera
    {
        /// <summary>
        /// 所属逻辑相机组ID列表
        /// </summary>
        public List<GroupID> LogicCameraGroupIds { get; set; } = new List<GroupID>();
    }

    /// <summary>
    /// 物理相机列表
    /// </summary>
    public class PhysicalCameraList : List<PhysicalCamera>
    {
    }
}
