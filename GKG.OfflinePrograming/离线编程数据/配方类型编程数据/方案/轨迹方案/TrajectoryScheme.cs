namespace GKG
{
    /// <summary>
    /// 轨迹配置方案
    /// 对应 V2：【方案】/ 轨迹配置方案列表 / 轨迹配置方案
    /// </summary>
    public class TrajectoryScheme
    {
        /// <summary>
        /// 方案基本信息
        /// </summary>
        public SchemeBasicInfo SchemeBasicInfo { get; set; } = new SchemeBasicInfo();

        /// <summary>
        /// 轨迹设置信息
        /// </summary>
        public TrajectoryCfgInfo TrajectoryCfgInfo { get; set; } = new TrajectoryCfgInfo();
    }
    /// <summary>
    /// 轨迹配置方案列表
    /// </summary>
    public class TrajectorySchemeList : List<TrajectoryScheme>
    {
    }
}
