using GF_Gereric;
using Griffins.ImeIOT.Generic.ElectronicControl;

namespace GKG
{
    namespace ElectronicControl
    {
        namespace General
        {
            /// <summary>
            /// 串口型压力传感器初始化参数。
            /// </summary>
            public class PressureSensorSerialPortInitParams
            {
                /// <summary>
                /// 串口初始化参数（SerialConfig 的 JSON 字节）。
                /// </summary>
                public byte[] SerialConfig = new byte[0];

                /// <summary>
                /// 读取压力值的命令（十六进制字符串，例如 "010400000002"）。
                /// </summary>
                public string ReadCommandHex = "010400000002";

                /// <summary>
                /// 返回帧中压力数值的起始字节下标。
                /// </summary>
                public int ValueStartIndex = 3;

                /// <summary>
                /// 返回帧中压力数值占用的字节数（大端）。
                /// </summary>
                public int ValueLength = 2;

                /// <summary>
                /// 原始值换算系数（压力值 = 原始值 × Scale）。
                /// </summary>
                public double Scale = 0.01;

                /// <summary>
                /// 压力单位。
                /// </summary>
                public string Unit = "kPa";
            }

            /// <summary>
            /// 串口型压力传感器（参照 MeasureHeightSSZNSD33 的串口读写做法）。
            /// </summary>
            public class PressureSensorSerialPort : PressureSensorBase, IPressureSensor
            {
                #region 私有字段

                private PressureSensorSerialPortInitParams initParams = new PressureSensorSerialPortInitParams();

                #endregion

                #region 公有属性

                /// <summary>
                /// 当前压力值。
                /// </summary>
                public override double CurrentPressure => ReadPressure();

                #endregion

                #region 公有方法

                /// <summary>
                /// 初始化。
                /// </summary>
                /// <param name="initParams">初始化参数。</param>
                public override void Init(byte[] initParams)
                {
                    if (initParams != null && initParams.Length > 0)
                    {
                        PressureSensorSerialPortInitParams parsed =
                            JsonObjConvert.FromJSonBytes<PressureSensorSerialPortInitParams>(initParams);
                        if (parsed != null)
                            this.initParams = parsed;
                    }

                    if (communicator == null)
                    {
                        communicator = new SerialPortCommunicate();
                        communicator.Init(this.initParams.SerialConfig);
                        communicator.Open(1000);
                    }
                }

                /// <summary>
                /// 读取一次压力值。
                /// </summary>
                /// <returns>压力值。</returns>
                public override double ReadPressure()
                {
                    if (communicator == null)
                    {
                        throw new GKGException(PressureSensorErrCodeConsts.NotInit,
                            PressureSensorErrCodeConsts.NotInitText,
                            PressureSensorErrCodeConsts.NotInitText);
                    }

                    bool writeRtn = communicator.Write(StringConverter.StringToHexBytes(initParams.ReadCommandHex));
                    if (!writeRtn)
                    {
                        throw new GKGException(PressureSensorErrCodeConsts.WriteFail,
                            PressureSensorErrCodeConsts.WriteFailText,
                            PressureSensorErrCodeConsts.WriteFailText);
                    }

                    bool readRtn = communicator.Read(out byte[] returnBytes);
                    int needLength = initParams.ValueStartIndex + initParams.ValueLength;
                    if (!readRtn || returnBytes == null || returnBytes.Length < needLength)
                    {
                        throw new GKGException(PressureSensorErrCodeConsts.ReadFail,
                            PressureSensorErrCodeConsts.ReadFailText,
                            PressureSensorErrCodeConsts.ReadFailText);
                    }

                    return ParseValue(returnBytes);
                }

                #endregion

                #region 私有方法

                /// <summary>
                /// 按配置的起始下标与长度解析大端压力原始值，并乘以换算系数。
                /// </summary>
                private double ParseValue(byte[] bytes)
                {
                    int raw = 0;
                    for (int i = 0; i < initParams.ValueLength; i++)
                    {
                        raw = (raw << 8) | (bytes[initParams.ValueStartIndex + i] & 0xFF);
                    }
                    return raw * initParams.Scale;
                }

                #endregion
            }
        }
    }
}
