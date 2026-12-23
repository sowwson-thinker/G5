
namespace GKG
{
    public class CmdTypeCfgInfo
    {
        /// <summary>
        /// 指令执行方式
        /// 优先时需指定指令执行顺序
        /// </summary>
        public CmdExecType CmdExecType { get; set; }
        /// <summary>
        /// 屏蔽的指令列表
        /// </summary>
        public List<PrgCmdID> DisabledCmdIDList { get; set; } = new List<PrgCmdID>();
    }
    public enum CmdExecType
    {
        /// <summary>
        /// 缺省
        /// </summary>
        Default,
        /// <summary>
        /// 优先
        /// </summary>
        Priority
    }
}
