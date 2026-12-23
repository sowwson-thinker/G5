using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic.DevControlActivity;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.Map;

namespace GKG.Activity.General
{
    /// <summary>
    /// 显示信息活动参数
    /// </summary>
    public class ShowMessageActivity_Param : DevControlActivityCmd_Param_Base
    {
        public string Message { get; set; } = "";
    }
    /// <summary>
    /// 显示信息活动响应
    /// </summary>
    public class ShowMessageActivity_Response : Activity_Response_Base
    {
        public bool Success { get; set; }
        public ShowMessageActivity_Response(bool success) { Success = success; }
    }
    /// <summary>
    /// 显示信息活动
    /// </summary>
    public class ShowMessageActivity : IActivity
    {
        private readonly IDevControlActivityHost _activityHost;

        public ShowMessageActivity(IDevControlActivityHost activityHost)
        {
            _activityHost = activityHost ?? throw new ArgumentNullException(nameof(activityHost));
        }

        string IActivity.ActivityID => nameof(ShowMessageActivity);

        void IActivity.Execute(DevControlActivityCmd_Param_Base param)
        {
            if (param == null)
            {
                throw new ArgumentNullException("ShowMessageActivity 参数为空");
            }
            if (param is ShowMessageActivity_Param showMessageActivity_Param)
            {
                // 具体如何显示由宿主（机械模组）决定；宿主未实现时为空操作
                _activityHost.ShowMessage(showMessageActivity_Param.Message);
            }
        }
    }

}
