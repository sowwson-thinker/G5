using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.PF;

namespace GKG
{
    /// <summary>
    /// 串口设备执行器响应：返回电气管理创建并持有的执行器，其中已加入按请求参数和类型创建的串口设备实现。
    /// 响应只承载执行器引用；串口实例的连接、断开和销毁均由电气管理负责。
    /// </summary>
    public class SerialPortDriverResponse : MutualInfoResponseBase
    {
        /// <summary>
        /// 电气管理创建、连接并挂接了串口设备对象的设备控制指令执行器。
        /// </summary>
        public IDevControlCmdExecutor? SerialPortDriver { get; set; }
    }
}
