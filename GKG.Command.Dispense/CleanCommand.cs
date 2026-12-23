
namespace GKG.Command.Dispense
{
    /// <summary>
    /// 清洁类型
    /// </summary>
    public enum CleanType
    {
        /// <summary>
        /// 清胶
        /// </summary>
        CleanGlue,
        /// <summary>
        /// 排胶
        /// </summary>
        PureGlue,
        /// <summary>
        /// 擦拭
        /// </summary>
        Wipe,
    }
    /// <summary>
    /// 清洁指令
    /// </summary>
    public class CleanCommand
    {
        /// <summary>
        /// 清洁类型
        /// </summary>
        public CleanType CleanType { get; set; }
        public CleanCommand(CleanType cleanType)
        {
            CleanType = cleanType;
        }
    }
}
