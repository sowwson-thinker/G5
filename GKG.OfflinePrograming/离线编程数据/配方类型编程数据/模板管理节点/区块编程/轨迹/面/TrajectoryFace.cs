using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    public enum FaceType
    {
        Circle,
        Rectangle,
        Polygon
    }
    /// <summary>
    /// 面轨迹基类
    /// </summary>
    public abstract class TrajectoryFace : TrajectoryData
    {
        /// <summary>
        /// 轨迹类型：面
        /// </summary>
        public override TrajectoryType TrajectoryType => TrajectoryType.Face;
        /// <summary>
        /// 面类型
        /// </summary>
        public abstract FaceType FaceType { get; }
    }

}
