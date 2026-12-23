
namespace GKG.Command.General
{
    /// <summary>
    /// 检测指令
    /// </summary>
    public class DetectCommand
    {
        /// <summary>
        /// 检测点ID
        /// </summary>
        public DetectID DetectID;
        public DetectCommand(DetectID detectID)
        {
            DetectID = detectID;
        }
    }
}
