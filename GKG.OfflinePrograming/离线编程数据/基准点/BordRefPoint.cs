
namespace GKG
{

    /// <summary>
    /// 基准点
    /// </summary>
    public class RefPoint
    {
        /// <summary>
        /// X位置
        /// </summary>
        public double X { get; set; }
        /// <summary>
        /// Y位置
        /// </summary>
        public double Y { get; set; }
        /// <summary>
        /// 旋转角度
        /// </summary>
        public double Angle { get; set; }
    }

    /// <summary>
    /// 1.5 整板基准数据
    /// </summary>
    public class BoardRefData
    {
        /// <summary>整板基准点（轨迹显示用）</summary>
        public RefPoint BoardBasePoint { get; set; } = new RefPoint();

        /// <summary>整板Mark点集合（视觉全局定位）</summary>
        public List<MarkPoint> MarkPoints { get; set; } = new List<MarkPoint>();
    }
}
