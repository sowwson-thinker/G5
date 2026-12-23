using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 离线编程数据（与设备型号无关）
    /// 对应 V2：离线编程数据对象 / 离线编程数据
    /// </summary>
    public class OffLinePrgData
    {
        /// <summary>
        /// 配方基本信息
        /// </summary>
        public RecipeBaseInfo RecipeBaseInfo { get; set; } = new RecipeBaseInfo();

        /// <summary>
        /// 底图
        /// </summary>
        public BaseMap BaseMap { get; set; } = new BaseMap();

        /// <summary>
        /// 障碍数据
        /// </summary>
        public ObstacleData ObstacleData { get; set; } = new ObstacleData();

        /// <summary>
        /// 整板基准点
        /// </summary>
        public RefPoint BoardRefPoint { get; set; } = new RefPoint();

        /// <summary>
        /// 整板Mark点
        /// </summary>
        public MarkPoint BoardMarkPoint { get; set; } = new MarkPoint();

        /// <summary>
        /// 器件类型模板库（V2 新增，原「模板类型信息列表」已移除）
        /// </summary>
        public DeviceTemplateLib DeviceTemplateLib { get; set; } = new DeviceTemplateLib();

        /// <summary>
        /// 【轨迹模板】模板管理节点
        /// </summary>
        public TemplateManagement TrajTemplateManagement { get; set; } = new TemplateManagement();

        /// <summary>
        /// 【区域管理】区域管理信息
        /// 区域与模板互相嵌套：区域 → 自定义模板 → 子区域管理信息 → 子区域 …
        /// </summary>
        public AreaManagementInfo AreaManagementInfo { get; set; } = new AreaManagementInfo();

        /// <summary>
        /// 配方类型编程数据列表
        /// </summary>
        public RecipePrgDataList RecipeTypePrgDataList { get; set; } = new RecipePrgDataList();

        /// <summary>
        /// 编辑信息
        /// 界面自身的元数据（视图状态等），由程序读写，不需要在界面上配置
        /// </summary>
        public byte[] EditInfo { get; set; } = new byte[0];

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static OffLinePrgData FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<OffLinePrgData>(json);
        }

        public static OffLinePrgData FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<OffLinePrgData>(data);
        }
    }
}
