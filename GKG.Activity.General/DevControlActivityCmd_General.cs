using GKG.Activity.General;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic.DevControlActivity;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.WorkFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.DevActivityCmd.General
{
    public class DevControlActivityCmd_General : IDevControlActivityCmd
    {
        public const string CategoryId = "General";

        private readonly IDevControlActivityHost _activityHost;

        public DevControlActivityCmd_General(IDevControlActivityHost activityHost)
        {
            _activityHost = activityHost ?? throw new ArgumentNullException(nameof(activityHost));
        }

        void IDevControlActivityCmd.ExecCmd(string cmdID, DevControlActivityCmd_Param_Base param, IWorkFlowActivityCallBack iWorkFlowActivityCallBack)
        {
            switch (cmdID)
            {
                case DevControlActivityCmd_General_IDs.ShowMessageActivity:
                    {
                        IActivity activity = new ShowMessageActivity(_activityHost);
                        activity.Execute(param);
                    }
                    break;
                case DevControlActivityCmd_General_IDs.MarkActivity:
                    {
                        IActivity activity = new MarkActivity(_activityHost);
                        activity.Execute(param);
                    }
                    break;
                case DevControlActivityCmd_General_IDs.CountPanelActivity:
                    {
                        // 大板/小板计数不需要机械手，也不依赖宿主
                        IActivity activity = new CountPanelActivity();
                        activity.Execute(param);
                    }
                    break;
            }
        }

        void IDevControlActivityCmd.Init()
        {

        }

        bool IDevControlActivityCmd.SupportsCommand(string cmdID)
        {
            switch (cmdID)
            {
                case DevControlActivityCmd_General_IDs.ShowMessageActivity:
                case DevControlActivityCmd_General_IDs.MarkActivity:
                case DevControlActivityCmd_General_IDs.CountPanelActivity:
                    return true;
                default:
                    return false;
            }
        }
    }
}
