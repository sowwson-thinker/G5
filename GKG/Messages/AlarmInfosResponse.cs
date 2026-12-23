using Griffins.PF;

namespace GKG
{
    /// <summary>
    /// 告警信息响应消息：设备管理机械模组收到告警后返回的应答。
    /// </summary>
    public class AlarmInfosResponse : MutualInfoResponseBase
    {
        /// <summary>
        /// 是否已接收该告警
        /// </summary>
        public bool Received { get; set; } = true;
    }
}
