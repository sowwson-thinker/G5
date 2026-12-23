using Griffins.ImeIOT.Generic.DevControlCmd;

namespace GKG.Activity.General
{
    /// <summary>
    /// 活动对宿主（机械模组）的最小依赖面。
    ///
    /// 活动实现不再直接依赖平台的 <c>IDevControlCmdExecutor</c> / <c>IMMCmdExecutorCallBack</c>，
    /// 改由机械模组实现本接口注入。这样：
    /// 1）活动库保持通用，不反向依赖具体机械模组；
    /// 2）机械模组只把「活动真正需要的能力」交出去，而不是整个平台大接口；
    /// 3）不需要机械手的活动（如大板/小板计数）完全不接收任何依赖。
    /// </summary>
    public interface IDevControlActivityHost
    {
        /// <summary>
        /// 执行设备控制指令（运动插补、Mark 识别等）。
        /// 不返回响应对象：活动侧从不使用返回值（多条指令只关心是否下发成功），
        /// 这样也让实现方可以把指令转发给子机械模组而不必把响应对象搬过边界。
        /// </summary>
        /// <param name="cmdID">设备控制指令ID</param>
        /// <param name="param">指令参数</param>
        /// <param name="timeout">超时时间（毫秒）</param>
        void ExecCmd(string cmdID, DevControlCmd_Param_Base param, int timeout);

        /// <summary>
        /// 显示信息（由宿主决定实现方式；未实现时为空操作）。
        /// </summary>
        /// <param name="message">要显示的信息</param>
        void ShowMessage(string message);
    }
}
