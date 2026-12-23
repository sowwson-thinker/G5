
namespace GKG.Command
{
    /// <summary>
    /// 显示信息指令
    /// </summary>
    public class ShowMessageCommand
    {
        /// <summary>
        /// 要显示的信息
        /// </summary>
        public string Message { get; set; } = "";
        public ShowMessageCommand(string message)
        {
            Message = message;
        }
    }
}
