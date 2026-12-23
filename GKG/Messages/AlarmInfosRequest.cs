using Griffins;
using Griffins.PF;
using System;

namespace GKG
{
    /// <summary>
    /// 告警信息请求消息：各机械模组/子模组通过互斥消息把告警上报给设备管理机械模组。
    /// 发送方式（在任意模组中）：
    /// <code>
    /// ServerInnerInfoSender.SendMutualInfo(
    ///     AlarmInfosRequest.InfoKindID,
    ///     new AlarmInfosRequest(moduleID, moduleName, alarmLevel, alarmMessage));
    /// </code>
    /// </summary>
    public class AlarmInfosRequest : MutualInfoBase
    {
        /// <summary>
        /// 互斥消息种类ID。
        /// </summary>
        public static readonly GriffinsInfoKindID InfoKindID = new GriffinsInfoKindID("{E8532E42-69D2-45AC-804E-CA714F00BD15}");

        /// <summary>
        /// 创建空消息实例，供反序列化使用。
        /// </summary>
        public AlarmInfosRequest()
        {

        }

        /// <summary>
        /// 创建告警信息请求。
        /// </summary>
        /// <param name="moduleID">模组ID</param>
        /// <param name="moduleName">模组名</param>
        /// <param name="alarmLevel">告警级别 1:一般 2:严重 3:非常严重</param>
        /// <param name="alarmMessage">告警信息</param>
        public AlarmInfosRequest(string moduleID, string moduleName, int alarmLevel, string alarmMessage)
        {
            ModuleID = moduleID;
            ModuleName = moduleName;
            AlarmLevel = alarmLevel;
            AlarmMessage = alarmMessage;
            AlarmTime = DateTime.Now;
        }

        /// <summary>
        /// 模组ID
        /// </summary>
        public string ModuleID { get; set; }

        /// <summary>
        /// 模组名
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// 告警级别
        /// </summary>
        public int AlarmLevel { get; set; }

        /// <summary>
        /// 告警产生时间
        /// </summary>
        public DateTime AlarmTime { get; set; }

        /// <summary>
        /// 告警信息
        /// </summary>
        public string AlarmMessage { get; set; }
    }
}
