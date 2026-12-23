using Griffins.ImeIOT.Generic.ElectronicControl;
using System;

namespace GKG
{
    namespace ElectronicControl
    {
        namespace General
        {
            /// <summary>
            /// 压力传感器类型。
            /// </summary>
            public enum PressureSensorType
            {
                /// <summary>
                /// 串口型压力传感器。
                /// </summary>
                SerialPort = 0,
            }

            /// <summary>
            /// 压力传感对象接口（参照测高、扫码等对象）。
            /// </summary>
            public interface IPressureSensor
            {
                /// <summary>
                /// 当前压力值（实时读取）。
                /// </summary>
                double CurrentPressure { get; }

                /// <summary>
                /// 初始化。
                /// </summary>
                /// <param name="initParams">初始化参数（各实现自定义结构）。</param>
                void Init(byte[] initParams);

                /// <summary>
                /// 读取一次压力值。
                /// </summary>
                /// <returns>压力值。</returns>
                double ReadPressure();
            }

            /// <summary>
            /// 压力传感对象基类（参照 MeasureHeightBase）。
            /// </summary>
            public abstract class PressureSensorBase : IPressureSensor
            {
                #region 受保护字段

                /// <summary>
                /// 通信链路对象（串口等）。
                /// </summary>
                protected ICommLinkExecutor communicator;

                #endregion

                #region 公有属性

                /// <summary>
                /// 当前压力值。
                /// </summary>
                public abstract double CurrentPressure { get; }

                #endregion

                #region 公有方法

                /// <summary>
                /// 初始化。
                /// </summary>
                /// <param name="initParams">初始化参数。</param>
                public abstract void Init(byte[] initParams);

                /// <summary>
                /// 读取一次压力值。
                /// </summary>
                /// <returns>压力值。</returns>
                public abstract double ReadPressure();

                #endregion
            }

            /// <summary>
            /// 压力传感对象工厂（参照 MeasureHeightFactory）。
            /// </summary>
            public static class PressureSensorFactory
            {
                /// <summary>
                /// 创建压力传感器实例。
                /// </summary>
                /// <param name="pressureSensorType">压力传感器类型。</param>
                /// <returns>压力传感器实例。</returns>
                public static IPressureSensor CreatePressureSensor(PressureSensorType pressureSensorType)
                {
                    switch (pressureSensorType)
                    {
                        case PressureSensorType.SerialPort:
                            return new PressureSensorSerialPort();

                        default:
                            throw new ArgumentOutOfRangeException(nameof(pressureSensorType), pressureSensorType, null);
                    }
                }
            }
        }
    }
}
