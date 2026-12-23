
using Newtonsoft.JsonG;

namespace GKG
{
    public enum ExceptType
    {
        /// <summary>
        /// 常规
        /// </summary>
        Normal,
        /// <summary>
        /// 取反
        /// </summary>
        Invert
    }
    public enum CoatingType
    {
        /// <summary>
        /// 弓型
        /// </summary>
        BowShape,
        /// <summary>
        /// 漩涡型
        /// </summary>
        SwirlShape,
        /// <summary>
        /// 一字型
        /// </summary>
        LineShape,
        /// <summary>
        /// 圆圈型
        /// </summary>
        CircleShape,
        /// <summary>
        /// 外轮廓逼近型
        /// </summary>
        OutlineApproxShape,
    }
    /// <summary>
    /// 涂覆
    /// </summary>
    public class TrajectoryCoating : TrajectoryData
    {
        public override TrajectoryType TrajectoryType => TrajectoryType.Coating;
        /// <summary>
        /// 涂覆区域形状
        /// </summary>
        [JsonConverter(typeof(TrajectoryFaceJsonConverter))]
        public TrajectoryFace CoatingShape { get; set; }
        /// <summary>
        /// 排除区域形状
        /// </summary>
        [JsonConverter(typeof(TrajectoryFaceJsonConverter))]
        public TrajectoryFace ExceptShape { get; set; }
        /// <summary>
        /// 排除方式
        /// </summary>
        public ExceptType ExceptType { get; set; }
        /// <summary>
        /// 涂覆执行方式
        /// </summary>
        public CoatingType CoatingType { get; set; }

    }
}
