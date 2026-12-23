using GKG;
using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    public class CircleFace: TrajectoryFace
    {
        /// <summary>
        /// 面类型：圆形
        /// </summary>
        public override FaceType FaceType => FaceType.Circle;
        /// <summary>
        /// 圆弧起始点
        /// </summary>
        public AxisConstantValues[] StartPoint { get; set; } = new AxisConstantValues[0];
        /// <summary>
        /// 圆弧中间点
        /// </summary>
        public AxisConstantValues[] MiddlePoint { get; set; } = new AxisConstantValues[0];
        /// <summary>
        /// 圆弧结束点
        /// </summary>
        public AxisConstantValues[] EndPoint { get; set; } = new AxisConstantValues[0];

    }
}
