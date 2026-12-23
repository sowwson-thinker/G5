using GKG.ElectronicControl;
using GKG.Robot;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.Vision;
using GKG.Vision;
using System;
using System.Collections.Generic;

namespace GKG
{
    namespace MotionControl
    {

        /// <summary>
        /// 基础设备控制指令执行器：负责轴、IO、视觉控制指令，并按指令 ID 路由到外部显式加入的设备控制对象。
        /// 设备对象（通常是继承通用串口类 <see cref="SerialPortRobot"/> 的具体串口设备）由电气管理创建、连接并持有，
        /// 通过 <see cref="AddSerialPortDevice"/> 加入本执行器；本执行器只做指令路由，不创建、不连接、不销毁串口实例。
        /// </summary>
        public class BasicRobot : DevControlCmdExecutorBase, IDevControlCmdExecutor, IStateIOBindable
        {
            /// <summary>
            /// 驱动绑定的状态量 IO 实例（key 为平台 IO 点位 GUID），由电器管理器创建驱动时一并绑定
            /// </summary>
            protected Dictionary<Guid, IStateReadWrite> stateIOInstances = new Dictionary<Guid, IStateReadWrite>();

            /// <summary>
            /// 外部显式加入本执行器的设备控制对象集合，仅用于设备控制指令路由。
            /// 本执行器不创建这些实例，不打开或关闭其连接，也不在释放时销毁它们。
            /// </summary>
            private readonly List<ISerialPortDevice> serialPortDevices = new List<ISerialPortDevice>();

            /// <summary>
            /// 将电气管理创建并连接好的串口设备对象加入本执行器，使设备控制指令能够路由到该实例。
            /// 本方法只保存引用，不连接、不销毁串口；串口实例仍由电气管理持有和释放。
            /// </summary>
            /// <param name="serialPortDevice">已创建好的串口设备对象</param>
            /// <exception cref="ArgumentNullException"><paramref name="serialPortDevice"/> 为空时抛出。</exception>
            public void AddSerialPortDevice(ISerialPortDevice serialPortDevice)
            {
                ArgumentNullException.ThrowIfNull(serialPortDevice);
                lock (serialPortDevices)
                {
                    serialPortDevices.Add(serialPortDevice);
                }
            }

            /// <summary>
            /// 绑定状态量 IO 实例（供 IO 控制指令使用）
            /// </summary>
            /// <param name="ioInstances">状态量 IO 实例（key 为平台 IO 点位 GUID）</param>
            public void SetStateIOInstances(Dictionary<Guid, IStateReadWrite> ioInstances)
            {
                stateIOInstances = ioInstances ?? new Dictionary<Guid, IStateReadWrite>();
            }

            protected override MotionControlCategoryID GetMotionControlCategoryID()
            {
                return new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase);
            }

            protected override IDevControlCmd _CreateDevControlCmdFactory(string cmdID, DevControlCmd_Param_Base param)
            {
                switch(cmdID)
                {
                    case DevControlCmdIDs.SingleAxisAbsoluteMove:
                        return new SingleAxisAbsoluteMove(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.SingleAxisRelativeMove:
                        return new SingleAxisRelativeMove(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.SingleAxisVelocityMove:
                        return new SingleAxisVelocityMove(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.SingleAxisGoHome:
                        return new SingleAxisGoHome(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.SingleAxisStop:
                        return new SingleAxisStop(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.TwoAxisCircularInterpolation:
                        return new TwoAxisCircularInterpolation(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.TwoAxisLinearInterpolation:
                        return new TwoAxisLinearInterpolation(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.ThreeAxisCircularInterpolation:
                        return new ThreeAxisCircularInterpolation(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.ThreeAxisLinearInterpolation:
                        return new ThreeAxisLinearInterpolation(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCmdIDs.SearchMark:
                        return new SearchMark(getVisionDriverByParam(param));
                    case DevControlCmdIDs.SetIOOutput:
                        return new SetIOOutput(stateIOInstances);
                    case DevControlCmdIDs.GetIOInput:
                        return new GetIOInput(stateIOInstances);
                    case DevControlCmdIDs.WaitIOInput:
                        return new WaitIOInput(stateIOInstances);
                    default:
                        return CreateSerialPortDeviceCommand(cmdID);
                }
            }

            /// <summary>
            /// 将非轴/IO/视觉类指令交给外部加入的串口设备对象，由具体设备按指令 ID 判断是否支持并创建对应命令。
            /// 本方法只做指令路由，不触发串口连接，也不负责串口对象的生命周期。
            /// </summary>
            /// <param name="cmdID">设备控制指令 ID</param>
            /// <returns>对应串口设备创建的命令对象</returns>
            /// <exception cref="NotImplementedException">没有任何已加入的串口实例支持该指令 ID 时抛出。</exception>
            private IDevControlCmd CreateSerialPortDeviceCommand(string cmdID)
            {
                ISerialPortDevice[] devices;
                lock (serialPortDevices)
                {
                    devices = serialPortDevices.ToArray();
                }

                foreach (ISerialPortDevice device in devices)
                {
                    IDevControlCmd? command = device.CreateCommand(cmdID);
                    if (command != null)
                    {
                        return command;
                    }
                }

                throw new NotImplementedException();
            }

            private IVisionDriver getVisionDriverByParam(DevControlCmd_Param_Base param)
            {
                if(param is VisionParam_Base visionParam)
                {
                    return VisionDriverCreator.CreateVisionDriver(visionParam.VisionID, "找不到视觉ID对应驱动", "获取视觉驱动无返回结果", "视觉驱动返回为空");
                }
                throw new Exception("获取视觉驱动失败");
            }
        }
    }
}
