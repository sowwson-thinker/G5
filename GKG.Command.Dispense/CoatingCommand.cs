
namespace GKG.Command.Dispense
{
    /// <summary>
    /// 涂覆指令
    /// </summary>
    public class CoatingCommand
    {
        /// <summary>
        /// 轨迹ID
        /// </summary>
        public TrajectoryID TrajectoryID {  get; set; }
        /// <summary>
        /// 涂覆类型
        /// </summary>
        public CoatingType CoatingType { get; set; }
        public CoatingCommand(TrajectoryID trajectoryID, CoatingType coatingType)
        {
            TrajectoryID = trajectoryID;
            CoatingType = coatingType;
        }
    }
}
