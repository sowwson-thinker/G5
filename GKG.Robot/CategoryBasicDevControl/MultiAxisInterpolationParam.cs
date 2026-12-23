using Griffins.ImeIOT.Generic.DevControlCmd;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    /// <summary>
    /// 多轴插补运动参数基类
    /// </summary>
    public abstract class MultiAxisInterpolationParamBase : DevControlCmd_Param_Base
    {
        /// <summary>
        /// 坐标系编号
        /// </summary>
        public int CoordinateSystemNo { get; set; } = 0;
        /// <summary>
        /// 绑定的轴
        /// </summary>
        public Guid[] AxisGuids { get; set; } = new Guid[0];
        /// <summary>
        /// 目标位置
        /// </summary>
        public double[] TargetPosition { get; set; } = new double[0];
        /// <summary>
        /// 速度
        /// </summary>
        public double Speed { get; set; }
        /// <summary>
        /// 加速度
        /// </summary>
        public double Acceleration { get; set; }
    }

    /// <summary>
    /// 圆弧插补参数基类
    /// </summary>
    public abstract class CircularInterpolationParam: MultiAxisInterpolationParamBase
    {
        /// <summary>
        /// 圆弧运动方向(顺时针/逆时针)
        /// </summary>
        public int ArcDirection { get; set; }
        /// <summary>
        /// 圆弧对应的圆心位置
        /// </summary>
        public double[] CenterPosition { get; set; } = new double[0];
    }

    /// <summary>
    /// 三轴圆弧插补参数
    /// </summary>
    public class ThreeAxisCircularInterpolationParam : CircularInterpolationParam
    {
    }

    /// <summary>
    /// 三轴直线插补参数
    /// </summary>
    public class ThreeAxisLinearInterpolationParam : MultiAxisInterpolationParamBase
    {
    }
    /// <summary>
    /// 二轴圆弧插补参数
    /// </summary>
    public class TwoAxisCircularInterpolationParam : CircularInterpolationParam
    {
    }
    /// <summary>
    /// 二轴直线插补参数
    /// </summary>
    public class TwoAxisLinearInterpolationParam : MultiAxisInterpolationParamBase
    {
    }
}
