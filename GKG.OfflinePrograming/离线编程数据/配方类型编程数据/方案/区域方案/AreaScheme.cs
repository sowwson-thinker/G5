namespace GKG
{
    /// <summary>
    /// 区域配置方案
    /// 对应 V2：【方案】/ 区域配置方案列表 / 区域配置方案
    /// </summary>
    public class AreaScheme
    {
        /// <summary>
        /// 方案基本信息
        /// </summary>
        public SchemeBasicInfo SchemeBasicInfo { get; set; } = new SchemeBasicInfo();

        /// <summary>
        /// 区域设置信息列表
        /// </summary>
        public AreaCfgInfoList AreaCfgInfos { get; set; } = new AreaCfgInfoList();

        /// <summary>
        /// 区域配方参数（可为空，为空则使用【缺省配方参数】）
        /// </summary>
        public AreaRecipeParamSet AreaRecipeParams { get; set; } = new AreaRecipeParamSet();
    }
    /// <summary>
    /// 区域配置方案列表
    /// </summary>
    public class AreaSchemeList : List<AreaScheme>
    {
    }
}
