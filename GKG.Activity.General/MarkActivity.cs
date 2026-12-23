using GKG.DevActivityCmd.General;
using GKG.MotionControl;
using GKG.Robot;
using GKG.Vision;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlActivity;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.Vision;
using Griffins.ImeIOT.OLP;
using Griffins.Map;

namespace GKG.Activity.General
{
    public class MarkActivity_Param : DevControlActivityCmd_Param_Base
    {
        public VisionID VisionID { get; set; }
        /// <summary>
        /// MarkID
        /// </summary>
        public MarkID MarkID { get; set; }
        /// <summary>
        /// Mark识别位置
        /// </summary>
        public LogicAxisesConstantValues[] Position { get; set; } = new LogicAxisesConstantValues[0];
        /// <summary>
        /// 运动参数
        /// </summary>
        public NonProcessingTrajectoryParameters MotionParam { get; set; } = new NonProcessingTrajectoryParameters();
        /// <summary>
        /// 搜索mark视觉参数
        /// </summary>
        public SearchMarkParams SearchMarkParam { get; set; } = new SearchMarkParams();
    }

    public class MarkActivity_Response : Activity_Response_Base
    {
        public SearchMarkResult Result { get; set; } = new SearchMarkResult();
        public MarkActivity_Response(SearchMarkResult result)
        {
            Result = result;
        }
    }

    /// <summary>
    /// Mark活动
    /// </summary>
    public class MarkActivity : IActivity
    {
        private readonly IDevControlActivityHost _activityHost;

        public MarkActivity(IDevControlActivityHost activityHost)
        {
            _activityHost = activityHost ?? throw new ArgumentNullException(nameof(activityHost));
        }

        string IActivity.ActivityID => nameof(MarkActivity);

        void IActivity.Execute(DevControlActivityCmd_Param_Base param)
        {
            if (param == null)
            {
                throw new ArgumentNullException("MarkActivity 参数为空");
            }
            if (param is MarkActivity_Param markActivity_Param)
            {
                // 移动到拍照位置
                MotionHelper.MoveTo(_activityHost, markActivity_Param.Position, markActivity_Param.MotionParam);
                // 拍照识别Mark
                // 注：原先这里把返回值强转成 SearchMark_Response 并赋给一个从不使用的局部变量，
                // 一旦宿主改为经子机械模组转发（返回值不再是被迫的类型）就会抛 InvalidCastException，
                // 因此直接下发、不接收返回值（返回值本来也没有任何使用点）。
                _activityHost.ExecCmd(DevControlCmdIDs.SearchMark, new SearchMark_Param
                {
                    VisionID = markActivity_Param.VisionID,
                    CommandParam = markActivity_Param.SearchMarkParam
                }, 4000);
                //return new MarkActivity_Response(searchMark_Response.Response);
            }
            //return new MarkActivity_Response(new SearchMarkResult
            //{
            //    IsOk = false
            //});
        }
    }
}
