namespace GKG
{
    /// <summary>
    /// 设备配方参数（与设备型号相关）
    /// 对应 V2：设备配方参数数据 / 设备类型配方参数列表 / 设备配方参数
    /// </summary>
    public class DevRecipeParam
    {
        /// <summary>
        /// 所属配方类型ID
        /// </summary>
        public RecipeTypeID RecipeTypeID { get; set; }

        /// <summary>
        /// 启用的区域配置方案ID
        /// </summary>
        public SchemeId AreaSchemeId { get; set; }

        /// <summary>
        /// 启用的轨迹配置方案ID
        /// </summary>
        public SchemeId TrajSchemeId { get; set; }

        /// <summary>
        /// 启用的指令配置方案ID
        /// </summary>
        public SchemeId CmdSchemeId { get; set; }

        /// <summary>
        /// 物理功能头列表
        /// </summary>
        public PhysicalFuncHeadList PhysicalFuncHeads { get; set; } = new PhysicalFuncHeadList();

        /// <summary>
        /// 物理相机列表
        /// </summary>
        public PhysicalCameraList PhysicalCameras { get; set; } = new PhysicalCameraList();

        /// <summary>
        /// 组件配方参数
        /// 机械模组、子机械模组配方参数
        /// </summary>
        public byte[] CompRecipeParam { get; set; } = new byte[0];

        /// <summary>
        /// 编辑信息
        /// 界面自身的元数据，由程序读写，不需要在界面上配置
        /// </summary>
        public byte[] EditInfo { get; set; } = new byte[0];

        /// <summary>
        /// 设备配方基准点
        /// </summary>
        public RefPoint DevRefPoint { get; set; } = new RefPoint();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DevRecipeParam FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DevRecipeParam>(json);
        }

        public static DevRecipeParam FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DevRecipeParam>(data);
        }
    }
}
