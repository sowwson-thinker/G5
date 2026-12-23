namespace GKG
{
    /// <summary>
    /// 轨迹设置信息
    /// 对应 V2：【方案】/ 轨迹配置方案列表 / 轨迹配置方案 / 轨迹设置信息
    /// </summary>
    public class TrajectoryCfgInfo
    {
        /// <summary>
        /// 轨迹屏蔽布尔表达式
        /// 符合轨迹屏蔽条件的轨迹会被屏蔽掉，表达式的变量为轨迹属性ID
        /// </summary>
        public string TrajDisableExpression { get; set; } = "";

        /// <summary>
        /// 轨迹配方参数（可为空，为空则使用【缺省配方参数】）
        /// </summary>
        public TrajRecipeParamSet TrajRecipeParams { get; set; } = new TrajRecipeParamSet();
    }
}
