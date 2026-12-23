
namespace GKG.Command.Dispense
{
    /// <summary>
    /// 抬针指令
    /// </summary>
    public class NeedleLiftCommand
    {
        /// <summary>
        /// 抬升高度
        /// </summary>
        public double LiftHeight {  get; set; }
        public NeedleLiftCommand(double LiftHeight)
        {
            this.LiftHeight = LiftHeight;
        }
    }
}
