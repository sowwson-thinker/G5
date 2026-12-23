
namespace GKG.Command.General.视觉定位
{
    /// <summary>
    /// 容错mark
    /// </summary>
    public class MarkToleranceCommand
    {
        /// <summary>
        /// MarkID
        /// </summary>
        public MarkID MarkID { get; set; }
        /// <summary>
        /// 容错范围
        /// </summary>
        public double ToleranceRange { get; set; }
        public MarkToleranceCommand(MarkID markID, double toleranceRange)
        {
            MarkID = markID;
            ToleranceRange = toleranceRange;
        }
    }
}
