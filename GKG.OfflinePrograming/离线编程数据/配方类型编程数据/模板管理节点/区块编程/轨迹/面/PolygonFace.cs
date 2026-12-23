using Griffins.ImeIOT.Generic;

namespace GKG
{
    /// <summary>
    /// 多边形
    /// </summary>
    public class PolygonFace : TrajectoryFace
    {
        /// <summary>
        /// 面类型：多边形
        /// </summary>
        public override FaceType FaceType => FaceType.Polygon;
        /// <summary>
        /// 顶点列表
        /// </summary>
        public List<AxisConstantValues[]> Vertexes {  get; set; } = new List<AxisConstantValues[]>();

    }
}
