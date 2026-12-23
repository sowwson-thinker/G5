

namespace GKG
{
    /// <summary>
    /// 流程变量
    /// </summary>
    public class WorkFlowVar
    {
        /// <summary>
        /// 变量ID
        /// </summary>
        public string VarId { get; set; } = "";
        /// <summary>
        /// 变量值
        /// </summary>
        public object Value { get; set; }
    }
    /// <summary>
    /// 工作流变量列表
    /// </summary>
    public class WorkFlowVarList : List<WorkFlowVar>
    {

    }
}
