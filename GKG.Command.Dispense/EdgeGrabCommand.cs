
namespace GKG.Command.Dispense
{
    /// <summary>
    /// 抓边指令
    /// </summary>
    public class EdgeGrabCommand
    {
        /// <summary>
        /// 轨迹ID
        /// </summary>
        public TrajectoryID TrajectoryID { get; set; }
        /// <summary>
        /// 视觉抓边参数
        /// </summary>
        public byte[] VisionEdgeGragParam {  get; set; }
        public EdgeGrabCommand(TrajectoryID trajectoryID, byte[] visionEdgeGragParam)
        {
            TrajectoryID = trajectoryID;
            VisionEdgeGragParam = visionEdgeGragParam;
        }
    }
}
