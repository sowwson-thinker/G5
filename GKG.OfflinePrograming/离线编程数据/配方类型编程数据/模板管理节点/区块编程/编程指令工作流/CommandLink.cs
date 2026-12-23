
namespace GKG
{

    /// <summary>
    /// 指令连线（流程跳转）
    /// </summary>
    public class CommandLink
    {
        /// <summary>
        /// 来源指令ID
        /// </summary>
        public PrgCmdID SourceCmdId { get; set; }
        /// <summary>
        /// 来源端口号
        /// </summary>
        public string SourcePort { get; set; } = "";
        /// <summary>
        /// 目标指令ID
        /// </summary>
        public PrgCmdID TargetCmdId { get; set; }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static CommandLink FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<CommandLink>(json);
        }

        public static CommandLink FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<CommandLink>(data);
        }
    }
    /// <summary>
    /// 指令连线列表
    /// </summary>
    public class CommandLinkList : List<CommandLink>
    {

    }
}
