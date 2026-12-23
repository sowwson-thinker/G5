namespace GKG.Command.Dispense
{
    /// <summary>
    /// 点胶指令
    /// </summary>
    public class DispenseCommand
    {
        /// <summary>
        /// 轨迹ID
        /// </summary>
        public TrajectoryID TrajectoryID { get; set; }

        public DispenseCommand(TrajectoryID trajectoryID)
        {
            TrajectoryID = trajectoryID;
        }
    }
}
