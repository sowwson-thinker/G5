
namespace GKG.Command.Dispense
{
    /// <summary>
    /// 移动指令
    /// </summary>
    public class MoveCommand
    {
        /// <summary>
        /// 轨迹ID
        /// </summary>
        public TrajectoryID TrajectoryID { get; set; }
        public MoveCommand(TrajectoryID trajectoryID)
        {
            TrajectoryID = trajectoryID;
        }
    }
}
