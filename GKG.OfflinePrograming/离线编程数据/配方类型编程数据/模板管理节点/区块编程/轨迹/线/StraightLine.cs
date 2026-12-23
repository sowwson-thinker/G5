using GKG;
using Griffins.ImeIOT.Generic;

namespace GKG
{
    /// <summary>
    /// 直线
    /// </summary>
    public class StraightLine : SingleLine
    {
        /// <summary>
        /// 线类型：直线
        /// </summary>
        public override LineType LineType => LineType.StraightLine;
        /// <summary>
        /// 起始点
        /// </summary>
        public AxisConstantValues[] StartPoint { get; set; } = new AxisConstantValues[0];
        /// <summary>
        /// 结束点
        /// </summary>
        public AxisConstantValues[] EndPoint { get; set; } = new AxisConstantValues[0];
    }
}
