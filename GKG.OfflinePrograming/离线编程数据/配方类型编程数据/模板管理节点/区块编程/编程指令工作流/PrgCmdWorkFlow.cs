using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 1.6.5 编程指令工作流
    /// </summary>
    public class ProgramCmdWorkFlow
    {
        #region 编程指令列表
        /// <summary>
        /// 指令编程列表
        /// </summary>
        public ProgramCommandList PrgCommands { get; set; } = new ProgramCommandList();
        /// <summary>
        /// 子编程工作流
        /// </summary>
        public List<SubWorkFlow> SubFlows { get; set; } = new List<SubWorkFlow>();
        #endregion

        #region 指令连线信息
        /// <summary>
        /// 指令连线，定义执行顺序
        /// </summary>
        public CommandLinkList CommandLinks { get; set; } = new CommandLinkList();
        #endregion

        #region 变量集
        /// <summary>
        /// 变量集：输入
        /// </summary>
        public WorkFlowVarList InputVars { get; set; } = new WorkFlowVarList();
        /// <summary>
        /// 变量集：输出
        /// </summary>
        public WorkFlowVarList OutputVars { get; set; } = new WorkFlowVarList();
        /// <summary>
        /// 变量集：内部变量
        /// </summary>
        public WorkFlowVarList InnerVars { get; set; } = new WorkFlowVarList();
        #endregion

        #region 同步ID集
        /// <summary>
        /// 同步ID集：工作流内部的同步ID集
        /// </summary>
        public SyncIDList WorkflowSync { get; set; } = new SyncIDList();
        /// <summary>
        /// 同步ID集：跨工作流的同步ID集
        /// </summary>
        public SyncIDList CrossSync { get; set; } = new SyncIDList();
        #endregion

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static ProgramCmdWorkFlow FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<ProgramCmdWorkFlow>(json);
        }

        public static ProgramCmdWorkFlow FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<ProgramCmdWorkFlow>(data);
        }
    }
}
