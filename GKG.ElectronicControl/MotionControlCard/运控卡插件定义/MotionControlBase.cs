using GKG.Log;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Collections.Concurrent;
using System.Timers;

namespace GKG
{
    namespace ElectronicControl
    {
        public abstract class MotionControlBase : IMotionControl
        {
            #region 受保护字段与属性

            /// <summary>
            /// 轴锁定互斥量
            /// </summary>
            protected ConcurrentDictionary<int, Mutex> AxisLock { get; set; } = new ConcurrentDictionary<int, Mutex>();
            /// <summary>
            /// 轴锁定句柄字典
            /// key:轴锁定句柄Guid
            /// value:轴号
            /// </summary>
            protected Dictionary<Guid, int> axisLockDict = new Dictionary<Guid, int>();

            /// <summary>
            /// IO锁定互斥量
            /// </summary>
            protected ConcurrentDictionary<int, Mutex> IoLock { get; set; } = new ConcurrentDictionary<int, Mutex>();

            /// <summary>
            /// Io锁定句柄字典
            /// key:Io锁定句柄Guid
            /// value:Io号
            /// </summary>
            protected Dictionary<Guid, int> IoLockDict = new Dictionary<Guid, int>();

            /// <summary>
            /// 退出循环标志
            /// </summary>
            protected bool ExitLoop = false;


            protected event EventHandler<AxisPositionChangedEventArgs>? _positionChanged;
            event EventHandler<AxisPositionChangedEventArgs> IMotionControl.PositionChanged
            {
                add
                {
                    _positionChanged += value;
                }

                remove
                {
                    _positionChanged -= value;
                }
            }

            #endregion

            #region 受保护方法

            /// <summary>
            /// 通过句柄获取轴号
            /// </summary>
            /// <param name="axisGuid">轴锁定句柄</param>
            /// <returns>轴号</returns>
            protected int GetAxisByGuid(Guid axisGuid)
            {
                if (!axisLockDict.ContainsKey(axisGuid))
                {
                    throw new ArgumentException(nameof(axisGuid), $"未找到对应的轴锁定句柄");
                }
                return axisLockDict[axisGuid];
            }

            /// <summary>
            /// 通过句柄获取IO号
            /// </summary>
            /// <param name="axisGuid">Io锁定句柄</param>
            /// <returns>IO号</returns>
            protected int GetIoByGuid(Guid ioGuid)
            {
                if (!IoLockDict.ContainsKey(ioGuid))
                {
                    throw new ArgumentException(nameof(ioGuid), $"未找到对应的IO锁定句柄");
                }
                return IoLockDict[ioGuid];
            }

            /// <summary>
            /// 获取轴的脉冲当量（mm/pulse）
            /// <para>PulseRatio 的约定为 pulse/um（即 每转脉冲 / 每转运动距离mm / 1000），脉冲当量(mm/pulse) = 1 / (1000 * PulseRatio)。</para>
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <returns>脉冲当量(mm/pulse)</returns>
            /// <exception cref="InvalidOperationException">出厂参数未初始化，或该轴脉冲比配置不合法</exception>
            /// <exception cref="ArgumentOutOfRangeException">出厂参数中不存在该轴号</exception>
            protected virtual double GetPulseEquivalent(int axis)
            {
                if (MotionControlFactoryParameters.Parameters == null)
                {
                    throw new InvalidOperationException("MotionControlFactoryParameters.Parameters未初始化");
                }

                MotionControlFactoryParameter? axisParameter = MotionControlFactoryParameters.FindByAxisNo(axis);
                if (axisParameter == null)
                {
                    throw new ArgumentOutOfRangeException(nameof(axis),
                        $"出厂参数中未找到轴号{axis}的配置（已配置轴号：{string.Join(",", MotionControlFactoryParameters.Parameters.Select(parameter => parameter.AxisNo))}）");
                }

                double pulseRatio = axisParameter.PulseRatioParameters.PulseRatio;
                // 注意：NaN 与任何值比较都是 false，必须用 IsFinite 一并拦住 NaN/±∞，否则会算出 NaN 或 0 的脉冲当量
                if (!double.IsFinite(pulseRatio) || pulseRatio <= 0)
                {
                    throw new InvalidOperationException($"轴{axis}的脉冲比(PulseRatio)必须是大于0的有限数值，当前值为{pulseRatio}（约定单位：pulse/um）");
                }

                //PulseRatio(pulse/um) -> 脉冲当量(mm/pulse) = 1 / (1000 * PulseRatio)
                return (1.0 / (1000.0 * pulseRatio));
            }

            /// <summary>
            /// 脉冲比转换，将物理量长度转换为脉冲数，mm->pulse（四舍五入，正负对称）
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="length">长度(mm)</param>
            /// <returns>长度对应的脉冲数(pulse)</returns>
            protected virtual int LengthToPulse(int axis, double length)
            {
                return (int)Math.Round(length / GetPulseEquivalent(axis), MidpointRounding.AwayFromZero);
            }

            /// <summary>
            /// 脉冲比转换，将脉冲数转换为物理量长度，pulse->mm
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="pulse">脉冲数(pulse)</param>
            /// <returns>脉冲数对应的长度(mm)</returns>
            protected virtual double PulseToLength(int axis, int pulse)
            {
                return pulse * GetPulseEquivalent(axis);
            }

            /// <summary>
            /// 将速度(mm/s)转换为脉冲/s的精确值（不取整）
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="speedMmPerSec">速度(mm/s)</param>
            /// <returns>脉冲速度(pulse/s)</returns>
            protected virtual double SpeedMmPerSecToPulsePerSExact(int axis, double speedMmPerSec)
            {
                // 速度(mm/s) / 脉冲当量(mm/脉冲) = 脉冲/s
                return speedMmPerSec / GetPulseEquivalent(axis);
            }

            /// <summary>
            /// 将速度(mm/s)转换为脉冲/s（四舍五入取整）
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="speedMmPerSec">速度(mm/s)</param>
            /// <returns>脉冲速度(pulse/s)</returns>
            protected virtual int SpeedMmPerSecToPulsePerS(int axis, double speedMmPerSec)
            {
                return (int)Math.Round(SpeedMmPerSecToPulsePerSExact(axis, speedMmPerSec), MidpointRounding.AwayFromZero);
            }

            /// <summary>
            /// 将速度(mm/s)转换为脉冲/ms的精确值（不取整）
            /// <para>注意：整数形式的脉冲/ms分辨率很粗（1 pulse/ms = 1000 pulse/s），低速时会取整为0导致轴不动；
            /// 需要低速精度时请用本方法，或改用 <see cref="SpeedMmPerSecToPulsePerSExact"/>。</para>
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="speedMmPerSec">速度(mm/s)</param>
            /// <returns>脉冲速度(pulse/ms)</returns>
            protected virtual double SpeedMmPerSecToPulsePerMsExact(int axis, double speedMmPerSec)
            {
                // 脉冲/s / 1000 = 脉冲/ms
                return SpeedMmPerSecToPulsePerSExact(axis, speedMmPerSec) / 1000.0;
            }

            /// <summary>
            /// 将速度(mm/s)转换为脉冲/ms（四舍五入取整）
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="speedMmPerSec">速度(mm/s)</param>
            /// <returns>脉冲速度(pulse/ms)</returns>
            protected virtual int SpeedMmPerSecToPulsePerMs(int axis, double speedMmPerSec)
            {
                return (int)Math.Round(SpeedMmPerSecToPulsePerMsExact(axis, speedMmPerSec), MidpointRounding.AwayFromZero);
            }

            /// <summary>
            /// 将加速度(mm/s²)转换为脉冲/s²的精确值
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="accelerationMmPerSec2">加速度(mm/s²)</param>
            /// <returns>加速度(pulse/s²)</returns>
            protected virtual double AccelerationMmPerSec2ToPulsePerS2(int axis, double accelerationMmPerSec2)
            {
                // 加速度(mm/s²) / 脉冲当量(mm/脉冲) = 脉冲/s²
                return accelerationMmPerSec2 / GetPulseEquivalent(axis);
            }

            /// <summary>
            /// 将加速度(mm/s²)转换为脉冲/ms²的精确值
            /// <para>注意：不能复用速度转换方法——脉冲/ms² 比 脉冲/ms 多一次 1/1000 的时间量纲换算（1 s² = 1e6 ms²）。</para>
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="accelerationMmPerSec2">加速度(mm/s²)</param>
            /// <returns>加速度(pulse/ms²)</returns>
            protected virtual double AccelerationMmPerSec2ToPulsePerMs2(int axis, double accelerationMmPerSec2)
            {
                // 脉冲/s² / 1e6 = 脉冲/ms²
                return AccelerationMmPerSec2ToPulsePerS2(axis, accelerationMmPerSec2) / 1000000.0;
            }

            /// <summary>
            /// 由"目标速度 + 加速时间"求加速度(pulse/ms²)，用于只给出时间和速度的场合（如回零、插补参数）
            /// </summary>
            /// <param name="axis">轴号</param>
            /// <param name="speedMmPerSec">目标速度(mm/s)</param>
            /// <param name="accelerationTimeSec">加速时间(s)，小于等于0时按1s处理</param>
            /// <returns>加速度(pulse/ms²)</returns>
            protected virtual double SpeedRampToAccelerationPulsePerMs2(int axis, double speedMmPerSec, double accelerationTimeSec)
            {
                if (accelerationTimeSec <= 0)
                {
                    accelerationTimeSec = 1.0;
                }

                // 加速度(pulse/ms²) = 速度(pulse/ms) / 加速时间(ms)
                return SpeedMmPerSecToPulsePerMsExact(axis, speedMmPerSec) / (accelerationTimeSec * 1000.0);
            }
            protected int _supportAxisNum { get; set; }

            /// <summary>
            /// 支持的轴数量
            /// </summary>
            public int SupportAxisNum
            {
                get => _supportAxisNum;
            }

            protected int _supportAnalogNum { get; set; }

            /// <summary>
            /// 支持的模拟量数量
            /// </summary>
            public int SupportAnalogNum => _supportAnalogNum;


            protected int _supportIoStateNum { get; set; }

            /// <summary>
            /// 支持的状态量数量
            /// </summary>
            public int SupportIoStateNum
            {
                get => _supportIoStateNum;
            }


            private Task axisPositionDetectTask;

            private bool exit = false;

            /// <summary>
            /// 出厂参数
            /// </summary>
            protected MotionControlFactoryParameters MotionControlFactoryParameters { get; set; } = new MotionControlFactoryParameters();

            /// <summary>
            /// 初始化参数
            /// </summary>
            protected MotionControlInitializationParameters MotionControlInitializationParameters { get; set; } = new MotionControlInitializationParameters();

            /// <summary>
            /// 设置出厂参数
            /// </summary>
            public virtual void SetFactoryParameters(MotionControlFactoryParameters motionControlFactoryParameters)
            {
                if (motionControlFactoryParameters == null)
                    throw new ArgumentException("无效的出厂参数");

                // 设置出厂参数
                MotionControlFactoryParameters = motionControlFactoryParameters;
            }

            /// <summary>
            /// 设置初始化参数
            /// </summary>
            public virtual void SetInitializationParameters(MotionControlInitializationParameters initializationParameters)
            {
                if (initializationParameters == null)
                    throw new ArgumentException("无效的初始化参数");

                MotionControlInitializationParameters = initializationParameters;
            }

            /// <summary>
            /// 初始化运控卡
            /// </summary>
            public virtual int IniMotionCard(int cardNo)
            {
                // 初始化轴锁定互斥量
                for (int i = 0; i < SupportAxisNum; i++)
                {
                    AxisLock[i] = new Mutex();
                }

                // 如果轴位置检测任务已存在，则取消旧任务，等待其退出后再重新创建
                if (axisPositionDetectTask != null)
                {
                    exit = true;
                    axisPositionDetectTask.Wait(1000);
                }

                exit = false;
                if(MotionControlFactoryParameters.Parameters != null)
                {
                    axisPositionDetectTask = Task.Run(() =>
                    {
                        AxisConstantValues[] axisConstantValues = new AxisConstantValues[SupportAxisNum];
                        for (int i = 0; i < SupportAxisNum; ++i)
                        {
                            axisConstantValues[i].Axis = i;
                            axisConstantValues[i].PositionValue = 0;
                        }
                        while (true)
                        {
                            if (exit)
                                break;
                            Dictionary<int, double> axisPosition = new Dictionary<int, double>();
                            for (int i = 0; i < MotionControlFactoryParameters.Parameters.Length; i++)
                            {
                                try
                                {
                                    double position = _GetAxisPos(MotionControlFactoryParameters.Parameters[i].AxisNo, MotionControlAxisPositionType.Command);
                                    if (axisConstantValues[i].PositionValue != position)
                                    {
                                        axisPosition.Add(MotionControlFactoryParameters.Parameters[i].AxisNo, position);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogTool.WriteLog(LogLevel.Error, "BasicLibrary", ex.Message, ex.Message);
                                }

                            }
                            if (axisPosition.Count > 0)
                            {
                                _positionChanged?.Invoke(this, new AxisPositionChangedEventArgs(axisPosition));
                            }
                            Thread.Sleep(10);
                        }
                    });
                }
                
                return 0;
            }

            /// <summary>
            /// 反初始化运控卡
            /// </summary>
            public virtual int CloseMotionCard(int cardNo)
            {
                exit = true;
                axisPositionDetectTask.Wait(1000);
                return 0;
            }

            /// <summary>
            /// 轴锁定 返回轴锁定句柄Guid
            /// </summary>
            public virtual Guid LockAxis(int axis, int timeOut)
            {
                if (AxisLock == null)
                    throw new InvalidOperationException("AxisLock未初始化");
                if (axis < 0 || axis >= SupportAxisNum)
                    throw new ArgumentOutOfRangeException(nameof(axis), "轴号超出范围");
                if (!TryLockAxis(axis, timeOut))
                {
                    throw new Exception($"轴{axis}超时未获取到轴锁定句柄");
                }
                if (axisLockDict.ContainsValue(axis))
                {
                    AxisLock[axis].ReleaseMutex();
                    throw new Exception($"轴{axis}已被锁定");
                }
                else
                {
                    Guid guid = Guid.NewGuid();
                    axisLockDict[guid] = axis;
                    AxisLock[axis].ReleaseMutex();
                    return guid;
                }
            }
            /// <summary>
            /// 轴解锁
            /// </summary>
            public virtual void UnLockAxis(Guid guid)
            {
                if (axisLockDict.ContainsKey(guid))
                {
                    axisLockDict.Remove(guid);
                }
                else
                {
                    throw new Exception($"找不到轴锁定句柄{guid.ToString()}解锁");
                }
            }

            private bool TryLockAxis(int axis, int timeout)
            {
                bool acquired = false;
                if (AxisLock.ContainsKey(axis))
                {
                    acquired = AxisLock[axis].WaitOne(timeout);
                }
                else
                {
                    AxisLock.TryAdd(axis, new Mutex());
                    acquired = AxisLock[axis].WaitOne(timeout);
                }
                return acquired;
            }

            /// <summary>
            /// 获取轴锁定状态
            /// </summary>
            public virtual bool GetAxisLockState(int axis)
            {
                return axisLockDict.ContainsValue(axis);
            }
            /// <summary>
            /// IO锁定
            /// </summary>
            public virtual Guid LockIO(int ioChannel)
            {
                if (IoLock == null)
                    throw new InvalidOperationException("IoLock未初始化");
                if (ioChannel < 0 || ioChannel >= SupportIoStateNum)
                    throw new ArgumentOutOfRangeException(nameof(ioChannel), "Io端口号超出范围");
                //bool acquired = IoLock[ioChannel].WaitOne();
                if (!TryLockIO(ioChannel))
                {
                    throw new Exception($"IO端口{ioChannel}未获取到IO锁定句柄");
                }
                if (IoLockDict.ContainsValue(ioChannel))
                {
                    IoLock[ioChannel].ReleaseMutex();
                    throw new Exception($"IO端口{ioChannel}已被锁定");
                }
                else
                {
                    Guid guid = Guid.NewGuid();
                    IoLockDict[guid] = ioChannel;
                    return guid;
                }
            }

            /// <summary>
            /// IO解锁
            /// </summary>
            public virtual int UnLockIO(Guid guid)
            {
                if (!IoLockDict.ContainsKey(guid))
                {
                    throw new Exception($"找不到IO锁定句柄{guid.ToString()}解锁");
                }
                else
                {
                    IoLock[IoLockDict[guid]].ReleaseMutex();
                    IoLockDict.Remove(guid);
                }
                return 0;
            }

            private bool TryLockIO(int ioChannel)
            {
                bool acquired = false;
                if (IoLock.ContainsKey(ioChannel))
                {
                    acquired = IoLock[ioChannel].WaitOne(1000);
                }
                else
                {
                    IoLock.TryAdd(ioChannel, new Mutex());
                    acquired = IoLock[ioChannel].WaitOne(1000);
                }
                return acquired;
            }

            /// <summary>
            /// 获取IO锁定状态
            /// </summary>
            public virtual bool GetIOState(int ioChannel)
            {
                return IoLockDict.ContainsValue(ioChannel);
            }

            protected abstract double _GetAxisPos(int axis, MotionControlAxisPositionType motionAxisType);
            #endregion

            #region 公有方法

            #region 运控接口实现
            int IMotionControl.IniMotionCard(int cardNo, byte[] cfgInfo)
            {
                throw new NotImplementedException();
            }

            int IMotionControl.CloseMotionCard(int cardNo)
            {
                throw new NotImplementedException();
            }

            void IMotionControl.SetAxisCfgInfo(int axisNo, byte[] cfgInfo)
            {

            }

            int IMotionControl.GetCardSoftVersion()
            {
                throw new NotImplementedException();
            }

            MotionControl_Cmd_Response_Base IMotionControl.ExecCmd(string cmdID, MotionControl_Cmd_Param_Base param)
            {
                return execCmd(cmdID, param);
            }
            protected virtual MotionControl_Cmd_Response_Base execCmd(string cmdID, MotionControl_Cmd_Param_Base param)
            {
                switch (cmdID)
                {
                    case MotionControlCategoryBaseCmdIds.LockAxis:
                        {
                            if (param is LockAxisCommandParam commandParam)
                            {
                                return new LockAxisCommandResult(LockAxis(commandParam.Axis, commandParam.TimeOut));
                            }
                        }
                        break;
                    case MotionControlCategoryBaseCmdIds.UnLockAxis:
                        {
                            if (param is UnLockAxisCommandParam commandParam)
                            {
                                UnLockAxis(commandParam.Guid);
                            }
                        }
                        break;
                    case MotionControlCategoryBaseCmdIds.SetFactoryParameters:
                        {
                            if(param is SetFactoryParametersCmdParam commandParam)
                            {
                                SetFactoryParameters(commandParam.MotionControlFactoryParameters);
                            }
                            return null!;
                        }
                    default:
                        throw new NotImplementedException($"未实现的运控命令{cmdID}");
                }
                return null!;
            }
            #endregion

            #region IO接口的实现


            protected abstract decimal _ReadAnlog(string channelID);
            decimal IAnalogStateIOBase.ReadAnlog(string channelID)
            {
                return _ReadAnlog(channelID);
            }
            protected abstract void _WriteAnlog(string channelID, decimal value);
            void IAnalogStateIOBase.WriteAnlog(string channelID, decimal value)
            {
                _WriteAnlog(channelID, value);
            }
            protected abstract bool _ReadState(string channelID);

            bool IAnalogStateIOBase.ReadState(string channelID)
            {
                return _ReadState(channelID);
            }

            protected abstract void _WriteState(string channelID, bool value);
            void IAnalogStateIOBase.WriteState(string channelID, bool value)
            {
                _WriteState(channelID, value);
            }

            protected abstract ChannelInfo _GetAnalogChannelInfo(string channelID);
            ChannelInfo IAnalogStateIOBase.GetAnalogChannelInfo(string channelID)
            {
                return _GetAnalogChannelInfo(channelID);
            }
            protected abstract ChannelInfo _GetStateChannelInfo(string channelID);

            ChannelInfo IAnalogStateIOBase.GetStateChannelInfo(string channelID)
            {
                return _GetStateChannelInfo(channelID);
            }

            int IMotionControl.SupportAxisNum => _supportAxisNum;

            protected abstract ChannelInfoList _GetAnalogChannelInfos();
            protected abstract ChannelInfoList _GetStateChannelInfos();

            ChannelInfoList IAnalogStateIOBase.AnalogChannelInfos => _GetAnalogChannelInfos();

            ChannelInfoList IAnalogStateIOBase.StateChannelInfos => _GetStateChannelInfos();

            #endregion IO接口的实现

            #endregion
        }

        /*public static class MotionControlBaseFactory
        {
            private static IMotionControlBase CreateMotionControl(MotionCardType motionCardType)
            {
                switch (motionCardType)
                {
                    case MotionCardType.DMC1000B:
                        return new MotionControlDmcAuto();

                    case MotionCardType.GC800:
                        return new MotionControlGaoChAuto();

                    default:
                        throw new NotImplementedException();
                }
            }
        }*/
    }
}