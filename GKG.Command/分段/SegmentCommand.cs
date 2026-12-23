
namespace GKG.Command.General
{
    public enum SegmentFunction
    {
        /// <summary>
        /// 分段运输
        /// </summary>
        SegmentTransport,
    }
    /// <summary>
    /// 分段指令
    /// </summary>
    public class SegmentCommand
    {
        /// <summary>
        /// 分段运输功能
        /// </summary>
        public SegmentFunction Function;
        public SegmentCommand(SegmentFunction function)
        {
            Function = function;
        }
    }
}
