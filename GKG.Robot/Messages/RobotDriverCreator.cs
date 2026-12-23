using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    public static class DevControlCmdExecutorCreator
    {
        /// <summary>
        /// 按轴绑定对象ID列表创建机械手驱动。
        /// 约束：同一请求中的所有轴必须绑定到同一张运控卡（由电器管理器校验）。
        /// </summary>
        /// <param name="axisBindingObjIDs">轴ID列表</param>
        /// <param name="DevControlCmdExecutorCatrgoryID">机械手类型ID</param>
        /// <param name="subMMAlias">子机械模组别名</param>
        /// <param name="trajectoryCollisionCheckers">防呆对象</param>
        /// <param name="axisMissingMsg">未配置轴信息</param>
        /// <param name="responseMissingMsg">响应信息</param>
        /// <param name="unavailableMsg">无法获取</param>
        /// <returns>机械手实例</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static IDevControlCmdExecutor CreateRobotDriver(
            List<Guid> axisBindingObjIDs, 
            string DevControlCmdExecutorCatrgoryID, 
            SubMMAlias subMMAlias, 
            List<ITrajectoryCollisionChecker> trajectoryCollisionCheckers, 
            string axisMissingMsg, 
            string responseMissingMsg,
            string unavailableMsg)
        {
            return CreateRobotDriver(axisBindingObjIDs, null, DevControlCmdExecutorCatrgoryID, subMMAlias, trajectoryCollisionCheckers, axisMissingMsg, responseMissingMsg, unavailableMsg);
        }

        /// <summary>
        /// 按轴绑定对象ID、IO点位ID列表创建驱动（轴、IO 至少配一个）。
        /// 一个调用完成"创建驱动 + 绑定资源"，资源由电器管理器统一创建并绑定：
        /// 1）轴用于运动指令；
        /// 2）IO 点位用于 IO 控制指令（指令直接使用驱动上绑定的实例，不再单独查询平台）；
        /// 3）轴、IO 都为空视为配置错误。
        /// </summary>
        /// <param name="axisBindingObjIDs">轴ID列表（可空）</param>
        /// <param name="ioGuids">IO点位ID列表（可空）</param>
        /// <param name="DevControlCmdExecutorCatrgoryID">机械手类型ID</param>
        /// <param name="subMMAlias">子机械模组别名</param>
        /// <param name="trajectoryCollisionCheckers">防呆对象</param>
        /// <param name="bindingMissingMsg">轴和 IO 都没配置时的提示</param>
        /// <param name="responseMissingMsg">响应信息</param>
        /// <param name="unavailableMsg">无法获取</param>
        /// <returns>绑定了轴、IO 资源的驱动实例</returns>
        public static IDevControlCmdExecutor CreateRobotDriver(
            List<Guid> axisBindingObjIDs,
            List<Guid> ioGuids,
            string DevControlCmdExecutorCatrgoryID,
            SubMMAlias subMMAlias,
            List<ITrajectoryCollisionChecker> trajectoryCollisionCheckers,
            string bindingMissingMsg,
            string responseMissingMsg,
            string unavailableMsg)
        {
            bool axisMissing = axisBindingObjIDs == null || axisBindingObjIDs.Count == 0;
            bool ioMissing = ioGuids == null || ioGuids.Count == 0;

            if (axisMissing && ioMissing)
                throw new InvalidOperationException(bindingMissingMsg);

            RobotDriverByAxisIdsRequest request = new RobotDriverByAxisIdsRequest(axisBindingObjIDs, ioGuids, DevControlCmdExecutorCatrgoryID, subMMAlias, trajectoryCollisionCheckers);

            var robotDriverResponses = ServerInnerInfoSender.SendMutualInfo(RobotDriverByAxisIdsRequest.InfoKindID, request);
            if (robotDriverResponses == null || robotDriverResponses.Count == 0)
                throw new InvalidOperationException(responseMissingMsg);

            RobotDriverByAxisIdsResponse robotDriverResponse = robotDriverResponses[0].Response as RobotDriverByAxisIdsResponse;
            if (robotDriverResponse?.RobotDriver == null)
                throw new InvalidOperationException(unavailableMsg);

            return robotDriverResponse.RobotDriver;
        }

        /// <summary>
        /// 串口设备专用：向电气管理发送携带完整串口参数和设备类型的请求，获取挂接了对应串口设备实现的设备控制指令执行器 BasicRobot。
        /// 该请求使用独立的串口消息类型和处理方法，不与轴、IO 点位或运控卡驱动创建混用。
        /// BasicRobot 只负责把串口设备指令路由给挂接的串口实例，不负责该实例的连接、断开或销毁。
        /// 电气管理负责按完整参数创建设备、触发连接、持有并销毁；调用方只保存执行器引用并发送指令，不主动释放执行器。
        /// </summary>
        /// <param name="ownerId">请求方实例标识；同一标识再次请求时电气管理先释放旧设备</param>
        /// <param name="serialPortParameters">完整通用串口参数</param>
        /// <param name="deviceType">设备类型标识，例如 <see cref="SerialPortDeviceTypes.RFIDReader"/></param>
        /// <returns>电气管理创建的、已挂接对应串口设备实现的设备控制指令执行器</returns>
        /// <exception cref="ArgumentNullException"><paramref name="serialPortParameters"/> 为空时抛出。</exception>
        /// <exception cref="ArgumentException"><paramref name="ownerId"/> 为空时抛出。</exception>
        /// <exception cref="ArgumentException">串口参数不合法时抛出。</exception>
        /// <exception cref="ArgumentException">设备类型标识为空白时抛出。</exception>
        /// <exception cref="InvalidOperationException">电气管理没有返回串口执行器时抛出。</exception>
        public static IDevControlCmdExecutor CreateSerialPortDriver(
            SerialPortParameters serialPortParameters,
            string deviceType,
            Guid ownerId)
        {
            ArgumentNullException.ThrowIfNull(serialPortParameters);
            serialPortParameters.Validate();
            if (ownerId == Guid.Empty)
            {
                throw new ArgumentException("串口设备所属方标识不能为空。", nameof(ownerId));
            }

            if (string.IsNullOrWhiteSpace(deviceType))
            {
                throw new ArgumentException("串口设备类型标识不能为空。", nameof(deviceType));
            }

            SerialPortDriverRequest request = new SerialPortDriverRequest(serialPortParameters, deviceType, ownerId);
            var serialDriverResponses = ServerInnerInfoSender.SendMutualInfo(SerialPortDriverRequest.InfoKindID, request);
            if (serialDriverResponses == null || serialDriverResponses.Count == 0)
                throw new InvalidOperationException("获取串口设备控制指令执行器无返回结果");

            SerialPortDriverResponse? serialDriverResponse = serialDriverResponses[0].Response as SerialPortDriverResponse;
            if (serialDriverResponse?.SerialPortDriver == null)
                throw new InvalidOperationException("电气管理器返回的串口设备控制指令执行器为空");

            return serialDriverResponse.SerialPortDriver;
        }
    }
}
