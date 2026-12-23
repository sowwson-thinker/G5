using Griffins.ImeIOT.Generic;


namespace GKG
{
    public class RectangleFace : TrajectoryFace
    {
        /// <summary>
        /// 面类型：矩形
        /// </summary>
        public override FaceType FaceType => FaceType.Rectangle;
        /// <summary>
        /// 顶点1
        /// </summary>
        public AxisConstantValues[] Vertex_1 { get; set; } = new AxisConstantValues[1];
        /// <summary>
        /// 顶点2
        /// </summary>
        public AxisConstantValues[] Vertex_2 { get; set; } = new AxisConstantValues[1];
        /// <summary>
        /// 顶点3
        /// </summary>
        public AxisConstantValues[] Vertex_3 { get; set; } = new AxisConstantValues[1];
        /// <summary>
        /// 顶点4
        /// </summary>
        public AxisConstantValues[] Vertex_4 { get; set; } = new AxisConstantValues[1];
    }
}
