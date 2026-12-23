
namespace GKG.Command.Dispense
{
    /// <summary>
    /// 开阀指令
    /// </summary>
    public class OpenValveCommand
    {
        /// <summary>
        /// 执行开或关
        /// </summary>
        public bool IsOpenValve {  get; set; }
        public OpenValveCommand(bool isOpenValve)
        {
            IsOpenValve = isOpenValve;
        }
    }
}
