namespace GKG
{
    /// <summary>
    /// 配方配置方案集合
    /// 对应 V3：配方类型编程数据 / 【方案】
    /// V2 已把「逻辑功能头组 / 逻辑相机组」由常量定义移入【方案】；
    /// V3 再把「配置信息」与「【缺省配方参数】」由配方类型编程数据下移到【方案】——
    /// 缺省配方参数是所有方案的兜底值，与方案放在一起；配置信息（功能参数界面控件）同样归到方案侧
    /// </summary>
    public class RecipeSchemeSet
    {
        /// <summary>
        /// 配置信息
        /// 不同的配方类型有自己的配置信息，如配方类型为点胶时，
        /// 点胶样式、预点胶配方参数就打包放在这里
        /// </summary>
        public byte[] ConfigInfo { get; set; } = new byte[0];

        /// <summary>
        /// 【缺省配方参数】
        /// 所有方案没定义具体参数时使用的兜底值
        /// </summary>
        public DefaultRecipeParams DefaultRecipeParams { get; set; } = new DefaultRecipeParams();

        /// <summary>
        /// 逻辑相机组信息列表
        /// </summary>
        public LogicCameraGroupInfoList LogicCameraGroupInfos { get; set; } = new LogicCameraGroupInfoList();

        /// <summary>
        /// 逻辑功能头组信息列表
        /// </summary>
        public LogicFuncHeadGroupInfoList LogicFuncHeadGroupInfos { get; set; } = new LogicFuncHeadGroupInfoList();

        /// <summary>
        /// 轨迹配置方案列表
        /// </summary>
        public TrajectorySchemeList TrajSchemes { get; set; } = new TrajectorySchemeList();

        /// <summary>
        /// 区域配置方案列表
        /// </summary>
        public AreaSchemeList AreaSchemes { get; set; } = new AreaSchemeList();

        /// <summary>
        /// 指令配置方案列表
        /// </summary>
        public CommandSchemeList CommandSchemes { get; set; } = new CommandSchemeList();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static RecipeSchemeSet FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<RecipeSchemeSet>(json);
        }

        public static RecipeSchemeSet FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<RecipeSchemeSet>(data);
        }
    }
}
