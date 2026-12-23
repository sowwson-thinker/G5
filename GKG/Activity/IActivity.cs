using Griffins.ImeIOT.Generic.DevControlActivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Activity.General
{
    /// <summary>
    /// 活动接口
    /// </summary>
    public interface IActivity
    {
        public string ActivityID { get; }
        public void Execute(DevControlActivityCmd_Param_Base param);
    }
}
