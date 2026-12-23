using BepuPhysics;
using GKG.Activity;
using GKG.Activity.General;
using GKG.MotionControl;
using GKG.Robot;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlActivity;
using Griffins.ImeIOT.Generic.DevControlCmd;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.DevActivityCmd.General
{
    public enum PanelType
    {
        /// <summary>
        /// 大板
        /// </summary>
        Large,
        /// <summary>
        /// 小板
        /// </summary>
        Tiny
    }
    public class CountPanelActivity_Param : DevControlActivityCmd_Param_Base
    {
        public PanelType Type { get; set; }
    }

    public class CountPanelActivity_Response : Activity_Response_Base
    {

    }

    /// <summary>
    /// Mark活动
    /// </summary>
    public class CountPanelActivity : IActivity
    {
        public static event Action<CountPanelActivity_Param>? CountEvent; 
        public CountPanelActivity()
        {

        }

        string IActivity.ActivityID => nameof(CountPanelActivity);

        void IActivity.Execute(DevControlActivityCmd_Param_Base param)
        {
            if (param == null)
            {
                throw new ArgumentNullException("MarkActivity 参数为空");
            }
            if (param is CountPanelActivity_Param countPanelActivity_Param)
            {
                CountEvent?.Invoke(countPanelActivity_Param);
            }
        }
    }
}
