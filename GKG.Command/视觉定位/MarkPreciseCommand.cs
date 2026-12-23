
namespace GKG.Command.General
{
    /// <summary>
    /// 准确mark
    /// </summary>
    public class MarkPreciseCommand
    {
        /// <summary>
        /// MarkID
        /// </summary>
        public MarkID MarkID {  get; set; }
        public MarkPreciseCommand(MarkID markID)
        {
            MarkID = markID;
        }
    }
}
