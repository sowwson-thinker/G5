
namespace GKG
{
    /// <summary>
    /// 轨迹类型
    /// </summary>
    public enum TrajectoryType
    {
        /// <summary>
        /// 点
        /// </summary>
        Dot,
        /// <summary>
        /// 线
        /// </summary>
        Line,
        /// <summary>
        /// 面
        /// </summary>
        Face,
        /// <summary>
        /// 涂覆
        /// </summary>
        Coating
    }

    /// <summary>
    /// 轨迹数据
    /// </summary>
    public abstract class TrajectoryData
    {
        /// <summary>
        /// 轨迹类型
        /// </summary>
        public abstract TrajectoryType TrajectoryType {  get; }
    }
}
