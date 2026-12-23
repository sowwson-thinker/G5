using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    public enum LineType
    {
        /// <summary>
        /// 直线
        /// </summary>
        StraightLine,
        /// <summary>
        /// 圆弧
        /// </summary>
        Arc,
        /// <summary>
        /// 线组
        /// </summary>
        LineGroup
    }
    /// <summary>
    /// 线轨迹基类
    /// </summary>
    public abstract class TrajectoryLine : TrajectoryData
    {
        /// <summary>
        /// 轨迹类型：线
        /// </summary>
        public override TrajectoryType TrajectoryType => TrajectoryType.Line;
        /// <summary>
        /// 线类型
        /// </summary>
        public abstract LineType LineType { get; }
    }

    /// <summary>
    /// 单条线轨迹
    /// </summary>
    public abstract class SingleLine : TrajectoryLine
    {

    }
}
