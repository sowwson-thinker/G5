using Avalonia.Controls.Shapes;
using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
namespace GKG.ElectronicControl
{
    namespace GMCMini
    {
        public class MotionControlGMCMini : MotionControlBase, IMotionControl
        {
            public MotionControlGMCMini() 
            {
                _supportAxisNum = 24;
                _supportIoStateNum = 255;
                _supportAnalogNum = 0;
            }
            public MotionControlGMCMini(byte[] cfgInfo)
            {
                if (cfgInfo != null && cfgInfo.Length > 0)
                {
                    GMCMiniMotionCardConfig config = JsonObjConvert.FromJSonBytes<GMCMiniMotionCardConfig>(cfgInfo);
                    _supportAxisNum = config.AxisCount;
                    _supportIoStateNum = config.StateChannelCount;
                    _supportAnalogNum = config.AnalogChannelCount;
                }
                analogChannelList = new ChannelInfoList();
                stateChannelList = new ChannelInfoList();

                for (ushort i = 0; i < _supportIoStateNum; i++)
                {
                    stateChannelList.Add(new ChannelInfo() { ChannelID = CreateChannelID(AnalogStateReadWriteMode.ReadOnly, i), ReadWriteMode = AnalogStateReadWriteMode.ReadOnly });
                    stateChannelList.Add(new ChannelInfo() { ChannelID = CreateChannelID(AnalogStateReadWriteMode.ReadWrite, i), ReadWriteMode = AnalogStateReadWriteMode.ReadWrite });
                }
            }
            private int IniMotionCard(int CardNo)
            {
                base.IniMotionCard(CardNo);
                analogChannelList = new ChannelInfoList();
                stateChannelList = new ChannelInfoList();

                for (ushort i = 0; i < _supportIoStateNum; i++)
                {
                    stateChannelList.Add(new ChannelInfo() { ChannelID = CreateChannelID(AnalogStateReadWriteMode.ReadOnly, i), ReadWriteMode = AnalogStateReadWriteMode.ReadOnly });
                    stateChannelList.Add(new ChannelInfo() { ChannelID = CreateChannelID(AnalogStateReadWriteMode.ReadWrite, i), ReadWriteMode = AnalogStateReadWriteMode.ReadWrite });
                }
                //debug
                int rtn = 0;                  // 指令返回值
                rtn = GMC_MINI.DLL_InitCard(); // 控制卡初始化

                if (rtn <= 0)//卡数量不大于0
                {
                    //debug
                    //return rtn;
                }
                return rtn;
            }

            /// <summary>
            /// 反初始化运控卡
            /// </summary>
            private int CloseMotionCard(int CardNo)
            {
                base.CloseMotionCard(CardNo);
                int rtn = GMC_MINI.DLL_CloseCard();
                return rtn;
            }

            /// <summary>
            /// 获取版本号
            /// </summary>
            private int GetCardSoftVersion()
            {
                return 0;
            }

            /// <summary>
            /// 读取单轴状态 是否报警,是否使能
            /// </summary>
            private bool GetAxisState(int axis, MotionControlAxisStatus motionStatus)
            {
                Thread.Sleep(10);
                bool isSignal = false;
                switch(motionStatus)
                {
                    case MotionControlAxisStatus.Origin:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axis, (int)GMC_MINI.EnumSensorType.SensorType_Home, 1) > 0;
                        break;
                    case MotionControlAxisStatus.ServoEnable:
                        isSignal = GMC_MINI.DLL_CheckServoOn(axis) > 0;
                        break;
                    case MotionControlAxisStatus.Alarm:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axis, (int)GMC_MINI.EnumSensorType.SensorType_Alarm, 1) > 0;
                        break;
                    case MotionControlAxisStatus.PositiveLimit:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axis, (int)GMC_MINI.EnumSensorType.SensorType_PositiveLimit, 1) > 0;
                        break;
                    case MotionControlAxisStatus.NegativeLimit:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axis, (int)GMC_MINI.EnumSensorType.SensorType_NegativeLimit, 1) > 0;
                        break;
                }
                return isSignal;
            }

            /// <summary>
            /// 读取单轴状态 是否报警,是否使能
            /// </summary>
            private bool GetAxisState(Guid guid, MotionControlAxisStatus motionStatus)
            {
                Thread.Sleep(10);
                bool isSignal = false;
                int axisNo = GetAxisByGuid(guid);
                switch (motionStatus)
                {
                    case MotionControlAxisStatus.Origin:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axisNo, (int)GMC_MINI.EnumSensorType.SensorType_Home, 1) > 0;
                        break;
                    case MotionControlAxisStatus.ServoEnable:
                        isSignal = GMC_MINI.DLL_CheckServoOn(axisNo) > 0;
                        break;
                    case MotionControlAxisStatus.Alarm:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axisNo, (int)GMC_MINI.EnumSensorType.SensorType_Alarm, 1) > 0;
                        break;
                    case MotionControlAxisStatus.PositiveLimit:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axisNo, (int)GMC_MINI.EnumSensorType.SensorType_PositiveLimit, 1) > 0;
                        break;
                    case MotionControlAxisStatus.NegativeLimit:
                        isSignal = GMC_MINI.DLL_GetAxisStatus(axisNo, (int)GMC_MINI.EnumSensorType.SensorType_NegativeLimit, 1) > 0;
                        break;
                }
                return isSignal;
            }

            /// <summary>
            /// 绝对运动
            /// </summary>
            private int AbsoluteMove(Guid guid, int motionType, double pos, double startSpeed,
                double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                Thread.Sleep(10);
                int axisNo = GetAxisByGuid(guid);
                int targetPosPulse = LengthToPulse(axisNo, pos);
                int targetSpeedPulsePerMs = SpeedMmPerSecToPulsePerS(axisNo, Math.Abs(maxSpeed));
                return GMC_MINI.DLL_AbsMove(axisNo, targetSpeedPulsePerMs, targetPosPulse);
            }

            /// <summary>
            /// 相对运动
            /// </summary>
            private int RelativeMove(Guid guid, int motionType, double pos, double startSpeed,
                double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                Thread.Sleep(10);
                int axisNo = GetAxisByGuid(guid);
                int distancePulse = LengthToPulse(axisNo, pos);
                int targetSpeedPulsePerMs = SpeedMmPerSecToPulsePerS(axisNo, Math.Abs(maxSpeed));
                return GMC_MINI.DLL_RelativeMove(axisNo, targetSpeedPulsePerMs, distancePulse);
            }

            /// <summary>
            /// 连续运动
            /// </summary>
            private int VelocityMove(Guid guid, int motionType, double startSpeed,
                double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                Thread.Sleep(10);
                int axisNo = GetAxisByGuid(guid);
                int targetSpeedPulsePerMs = SpeedMmPerSecToPulsePerS(axisNo, maxSpeed);
                return GMC_MINI.DLL_VelocityMove(axisNo, targetSpeedPulsePerMs);
            }

            /// <summary>
            /// 轴停止
            /// </summary>
            private int AxisStop(Guid guid, MotionControlAxisStopTypeConstants motionStopType)
            {
                Thread.Sleep(10);
                int rtn = 0;
                int axisNo = GetAxisByGuid(guid);
                rtn = AxisStop(axisNo, motionStopType);
                return rtn;
            }

            /// <summary>
            /// 轴停止
            /// </summary>
            private int AxisStop(int axisNo, MotionControlAxisStopTypeConstants motionStopType)
            {
                Thread.Sleep(10);
                int rtn = 0;
                rtn = GMC_MINI.DLL_Stop(axisNo);
                return rtn;
            }
            /// <summary>
            /// 单轴回零
            /// </summary>
            private int AxisHome(Guid guid)
            {
                Thread.Sleep(10);
                int rtn = 0;
                int axisNo = GetAxisByGuid(guid);
                int speed = SpeedMmPerSecToPulsePerS(axisNo, MotionControlFactoryParameters.FindByAxisNo(axisNo).AxisHomingParameters.HomingMaximumSpeed);
                rtn = GMC_MINI.DLL_HomeMove(axisNo, speed);

                return rtn;
            }

            /// <summary>
            /// 使能开关
            /// </summary>
            private int AxisEnabled(int axis, bool isEnabled)
            {
                Thread.Sleep(10);
                int rtn = GMC_MINI.DLL_SetServo(axis, isEnabled ? 1 : 0);
                return rtn;
            }

            /// <summary>
            /// 获取轴当前位置
            /// </summary>
            protected override double _GetAxisPos(int axis, MotionControlAxisPositionType motionAxisType)
            {
                Thread.Sleep(10);
                double posPulse = GMC_MINI.DLL_GetPos(axis);
                return PulseToLength(axis, (int)Math.Round(posPulse));
            }

            /// <summary>
            /// 获取轴当前位置
            /// </summary>
            private double GetAxisPos(Guid guid, MotionControlAxisPositionType motionAxisType)
            {
                Thread.Sleep(10);
                int axisNo = GetAxisByGuid(guid);
                double posPulse = GMC_MINI.DLL_GetPos(axisNo);
                return PulseToLength(axisNo, (int)Math.Round(posPulse));
            }

            /// <summary>
            /// 设置轴当前位置
            /// </summary>
            private double SetAxisPos(int axis, double axisPos)
            {
                Thread.Sleep(10);
                int axisPosPulse = LengthToPulse(axis, axisPos);
                int rtn = GMC_MINI.DLL_SetPos(axis, axisPosPulse);
                return rtn;
            }

            /// <summary>
            /// 等待轴停止运动
            /// </summary>
            private int WaitAxisStop(Guid guid, int timeOut)
            {
                Thread.Sleep(10);
                int rtn = 0;
                int axisNo = GetAxisByGuid(guid);
                rtn = GMC_MINI.DLL_WaitDone(axisNo, timeOut);
                return rtn;
            }

            /// <summary>
            /// 清除轴报警
            /// </summary>
            private int ClearAxisAlarm(Guid guid)
            {
                //无
                return 0;
            }

            /// <summary>
            /// 轴软限位设定
            /// </summary>
            private int SetAxisSoftLimit(Guid guid, MotionControlAxisSoftLimit motionAxisSoft)
            {
                return 0;
            }

            /// <summary>
            /// 轴软限位读取
            /// </summary>
            private MotionControlAxisSoftLimit GetAxisSoftLimit(int axis)
            {
                return new MotionControlAxisSoftLimit();
            }

            /// <summary>
            /// 轴软限位读取
            /// </summary>
            private MotionControlAxisSoftLimit GetAxisSoftLimit(Guid guid)
            {
                return new MotionControlAxisSoftLimit();
            }

            /// <summary>
            /// 获取单轴规划速度
            /// </summary>
            private double GetAxisPlanSpeed(int axis)
            {
                return 0;
            }

            /// <summary>
            /// 获取单轴规划速度
            /// </summary>
            private double GetAxisPlanSpeed(Guid guid)
            {
                int axisNo = GetAxisByGuid(guid);
                return 0;
            }

            /// <summary>
            /// 获取电机实际速度
            /// </summary>
            private double GetAxisActualSpeed(Guid guid)
            {
                Thread.Sleep(10);
                int axisNo = GetAxisByGuid(guid);
                int pulsePerMs = GMC_MINI.DLL_GetAxisVel(axisNo);
                return pulsePerMs * GetPulseEquivalent(axisNo) * 1000.0;
            }

            /// <summary>
            /// 获取电机实际速度
            /// </summary>
            private int GetAxisActualSpeed(int axis)
            {
                Thread.Sleep(10);
                int pulsePerMs = GMC_MINI.DLL_GetAxisVel(axis);
                return (int)Math.Round(pulsePerMs * GetPulseEquivalent(axis) * 1000.0);
            }

            /// <summary>
            /// 二轴直线插补
            /// </summary>
            private int TwoAxisLinearInterpolation(Guid[] guid, int coordinateSystemNo, double[] targetPos, int motionType, double startSpeed,
                double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                short rtn = 0;
                return rtn;
            }

            /// <summary>
            /// 三轴直线插补
            /// </summary>
            private int ThreeAxisLinearInterpolation(Guid[] guid, int coordinateSystemNo, double[] targetPos, int motionType, double startSpeed,
                double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                short rtn = 0;
                return rtn;
            }

            /// <summary>
            /// 二轴圆弧插补
            /// </summary>
            private int TwoAxisCircularInterpolation(Guid[] guid, int coordinateSystemNo, double[] targetPos, double[] centerCircle, int arcDirection, int motionType,
                double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                short rtn = 0;
                return rtn;
            }

            /// <summary>
            /// 三轴圆弧插补
            /// </summary>
            private int ThreeAxisCircularInterpolation(Guid[] guid, int coordinateSystemNo, double[] targetPos, double[] centerCircle, int arcDirection, int motionType,
                double startSpeed, double maxSpeed, double accTimeT, double decTimeT, double accTimeS, double decTimeS)
            {
                short rtn = 0;
                return rtn;
            }

            /// <summary>
            /// 设置运动参数
            /// </summary>
            private int SetAxisMoveParameter(Guid guid, MotionControlArcFeedForwardParameters motionForwardParamter, MotionControlPositionComparison2DParameters motion2DParamter)
            {
                return 0;
            }

            /// <summary>
            /// 读输入状态量
            /// </summary>
            private bool GetInputState(int ioChannel)
            {
                Thread.Sleep(10);
                int inputNum = GMC_MINI.DLL_ReadSingleBit(ioChannel);
                return (inputNum > 0);
            }

            /// <summary>
            /// 读输出状态量
            /// </summary>
            private bool GetOutputState(int ioChannel)
            {
                Thread.Sleep(10);
                int outputNum = GMC_MINI.DLL_ReadOutputBit(ioChannel);
                return (outputNum > 0);
            }

            /// <summary>
            /// 读输入输出状态量
            /// </summary>
            private bool GetInOutputState(Guid guid)
            {
                return false;
            }

            /// <summary>
            /// 写输出状态量
            /// </summary>
            private int SetOutputState(Guid guid, bool isHave)
            {
                Thread.Sleep(10);
                int ioChannel = GetIoByGuid(guid);
                int ioNum = isHave ? 1 : 0;
                int rtn = GMC_MINI.DLL_WriteOutputBit(ioChannel, ioNum);
                return rtn;
            }

            /// <summary>
            /// 读输入模拟量
            /// </summary>
            private double GetInputNum(int ioChannel)
            {
                return 0;
            }

            /// <summary>
            /// 读输出模拟量
            /// </summary>
            private double GetOutputNum(int ioChannel)
            {
                return 0;
            }

            /// <summary>
            /// 读输入输出模拟量
            /// </summary>
            private double GetInOutputNum(Guid guid)
            {
                return 0;
            }

            /// <summary>
            /// 写输入输出模拟量
            /// </summary>
            private double SetInOutputNum(Guid guid, double analogValue)
            {
                return 0;
            }

            #region 运控接口实现

            int IMotionControl.IniMotionCard(int cardNo, byte[] cfgInfo)
            {
                if (cfgInfo != null && cfgInfo.Length > 0)
                {
                    GMCMiniMotionCardConfig config = JsonObjConvert.FromJSonBytes<GMCMiniMotionCardConfig>(cfgInfo);
                    _supportAxisNum = config.AxisCount;
                    _supportIoStateNum = config.StateChannelCount;
                    _supportAnalogNum = config.AnalogChannelCount;
                }
                return IniMotionCard(cardNo);
            }

            MotionControl_Cmd_Response_Base IMotionControl.ExecCmd(string cmdID, MotionControl_Cmd_Param_Base param)
            {
                switch (cmdID)
                {
                    case MotionControlCategoryBaseCmdIds.SetFactoryParameters:
                        if (param is SetFactoryParametersCmdParam commandParam)
                        {
                            SetFactoryParameters(commandParam.MotionControlFactoryParameters);
                            return null;
                        }
                        break;
                    case MotionControlCategoryBaseCmdIds.GetAxisState:
                        if (param is GetAxisStateByAxisCommandParam getAxisStateByAxisParam)
                            return new GetAxisStateCommandResponse(GetAxisState(getAxisStateByAxisParam.Axis, getAxisStateByAxisParam.MotionStatus));
                        if (param is GetAxisStateByGuidCommandParam getAxisStateByGuidParam)
                            return new GetAxisStateCommandResponse(GetAxisState(getAxisStateByGuidParam.Guid, getAxisStateByGuidParam.MotionStatus));
                        break;

                    case MotionControlCategoryBaseCmdIds.AbsoluteMove:
                        if (param is AbsoluteMoveCommandParam absoluteMoveParam)
                            return new AbsoluteMoveCommandResponse(AbsoluteMove(absoluteMoveParam.Guid, absoluteMoveParam.MotionType, absoluteMoveParam.Pos,
                                absoluteMoveParam.StartSpeed, absoluteMoveParam.MaxSpeed, absoluteMoveParam.AccTimeT,
                                absoluteMoveParam.DecTimeT, absoluteMoveParam.AccTimeS, absoluteMoveParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.RelativeMove:
                        if (param is RelativeMoveCommandParam relativeMoveParam)
                            return new RelativeMoveCommandResponse(RelativeMove(relativeMoveParam.Guid, relativeMoveParam.MotionType, relativeMoveParam.Pos,
                                relativeMoveParam.StartSpeed, relativeMoveParam.MaxSpeed, relativeMoveParam.AccTimeT,
                                relativeMoveParam.DecTimeT, relativeMoveParam.AccTimeS, relativeMoveParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.VelocityMove:
                        if (param is VelocityMoveCommandParam velocityMoveParam)
                            return new VelocityMoveCommandResponse(VelocityMove(velocityMoveParam.Guid, velocityMoveParam.MotionType,
                                velocityMoveParam.StartSpeed, velocityMoveParam.MaxSpeed, velocityMoveParam.AccTimeT,
                                velocityMoveParam.DecTimeT, velocityMoveParam.AccTimeS, velocityMoveParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.AxisStop:
                        if (param is AxisStopCommandParam axisStopParam)
                            return new AxisStopCommandResponse(AxisStop(axisStopParam.Guid, axisStopParam.MotionStopType));
                        if (param is AxisStopByNoCommandParam axisStopByNoParam)
                            return new AxisStopCommandResponse(AxisStop(axisStopByNoParam.AxisNo, axisStopByNoParam.MotionStopType));
                        break;

                    case MotionControlCategoryBaseCmdIds.AxisHome:
                        if (param is AxisHomeCommandParam axisHomeParam)
                            return new AxisHomeCommandResponse(AxisHome(axisHomeParam.Guid));
                        break;

                    case MotionControlCategoryBaseCmdIds.AxisEnabled:
                        if (param is AxisEnabledCommandParam axisEnabledParam)
                            return new AxisEnabledCommandResponse(AxisEnabled(axisEnabledParam.Axis, axisEnabledParam.IsEnabled));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetAxisPos:
                        if (param is GetAxisPosByAxisCommandParam getAxisPosByAxisParam)
                            return new GetAxisPosCommandResponse(_GetAxisPos(getAxisPosByAxisParam.Axis, getAxisPosByAxisParam.MotionAxisType));
                        if (param is GetAxisPosByGuidCommandParam getAxisPosByGuidParam)
                            return new GetAxisPosCommandResponse(GetAxisPos(getAxisPosByGuidParam.Guid, getAxisPosByGuidParam.MotionAxisType));
                        break;

                    case MotionControlCategoryBaseCmdIds.SetAxisPos:
                        if (param is SetAxisPosCommandParam setAxisPosParam)
                            return new SetAxisPosCommandResponse(SetAxisPos(setAxisPosParam.Axis, setAxisPosParam.AxisPos));
                        break;

                    case MotionControlCategoryBaseCmdIds.WaitAxisStop:
                        if (param is WaitAxisStopCommandParam waitAxisStopParam)
                            return new WaitAxisStopCommandResponse(WaitAxisStop(waitAxisStopParam.Guid, waitAxisStopParam.TimeOut));
                        break;

                    case MotionControlCategoryBaseCmdIds.ClearAxisAlarm:
                        if (param is ClearAxisAlarmCommandParam clearAxisAlarmParam)
                            return new ClearAxisAlarmCommandResponse(ClearAxisAlarm(clearAxisAlarmParam.Guid));
                        break;

                    case MotionControlCategoryBaseCmdIds.SetAxisSoftLimit:
                        if (param is SetAxisSoftLimitCommandParam setAxisSoftLimitParam)
                            return new SetAxisSoftLimitCommandResponse(SetAxisSoftLimit(setAxisSoftLimitParam.Guid, setAxisSoftLimitParam.MotionAxisSoft));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetAxisSoftLimit:
                        if (param is GetAxisSoftLimitByAxisCommandParam getAxisSoftLimitByAxisParam)
                            return new GetAxisSoftLimitCommandResponse(GetAxisSoftLimit(getAxisSoftLimitByAxisParam.Axis));
                        if (param is GetAxisSoftLimitByGuidCommandParam getAxisSoftLimitByGuidParam)
                            return new GetAxisSoftLimitCommandResponse(GetAxisSoftLimit(getAxisSoftLimitByGuidParam.Guid));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetAxisPlanSpeed:
                        if (param is GetAxisPlanSpeedByAxisCommandParam getAxisPlanSpeedByAxisParam)
                            return new GetAxisPlanSpeedCommandResponse(GetAxisPlanSpeed(getAxisPlanSpeedByAxisParam.Axis));
                        if (param is GetAxisPlanSpeedByGuidCommandParam getAxisPlanSpeedByGuidParam)
                            return new GetAxisPlanSpeedCommandResponse(GetAxisPlanSpeed(getAxisPlanSpeedByGuidParam.Guid));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetAxisActualSpeed:
                        if (param is GetAxisActualSpeedByGuidCommandParam getAxisActualSpeedByGuidParam)
                            return new GetAxisActualSpeedCommandResponse(GetAxisActualSpeed(getAxisActualSpeedByGuidParam.Guid));
                        if (param is GetAxisActualSpeedByAxisCommandParam getAxisActualSpeedByAxisParam)
                            return new GetAxisActualSpeedCommandResponse(GetAxisActualSpeed(getAxisActualSpeedByAxisParam.Axis));
                        break;

                    case MotionControlCategoryBaseCmdIds.TwoAxisLinearInterpolation:
                        if (param is TwoAxisLinearInterpolationCommandParam twoAxisLinearInterpolationParam)
                            return new TwoAxisLinearInterpolationCommandResponse(TwoAxisLinearInterpolation(twoAxisLinearInterpolationParam.Guids,
                                twoAxisLinearInterpolationParam.CoordinateSystemNo,
                                twoAxisLinearInterpolationParam.TargetPos,
                                twoAxisLinearInterpolationParam.MotionType,
                                twoAxisLinearInterpolationParam.StartSpeed,
                                twoAxisLinearInterpolationParam.MaxSpeed,
                                twoAxisLinearInterpolationParam.AccTimeT,
                                twoAxisLinearInterpolationParam.DecTimeT,
                                twoAxisLinearInterpolationParam.AccTimeS,
                                twoAxisLinearInterpolationParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.ThreeAxisLinearInterpolation:
                        if (param is ThreeAxisLinearInterpolationCommandParam threeAxisLinearInterpolationParam)
                            return new ThreeAxisLinearInterpolationCommandResponse(ThreeAxisLinearInterpolation(threeAxisLinearInterpolationParam.Guids,
                                threeAxisLinearInterpolationParam.CoordinateSystemNo,
                                threeAxisLinearInterpolationParam.TargetPos,
                                threeAxisLinearInterpolationParam.MotionType,
                                threeAxisLinearInterpolationParam.StartSpeed,
                                threeAxisLinearInterpolationParam.MaxSpeed,
                                threeAxisLinearInterpolationParam.AccTimeT,
                                threeAxisLinearInterpolationParam.DecTimeT,
                                threeAxisLinearInterpolationParam.AccTimeS,
                                threeAxisLinearInterpolationParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.TwoAxisCircularInterpolation:
                        if (param is TwoAxisCircularInterpolationCommandParam twoAxisCircularInterpolationParam)
                            return new TwoAxisCircularInterpolationCommandResponse(TwoAxisCircularInterpolation(twoAxisCircularInterpolationParam.Guids,
                                twoAxisCircularInterpolationParam.CoordinateSystemNo,
                                twoAxisCircularInterpolationParam.TargetPos,
                                twoAxisCircularInterpolationParam.CenterCircle,
                                twoAxisCircularInterpolationParam.ArcDirection,
                                twoAxisCircularInterpolationParam.MotionType,
                                twoAxisCircularInterpolationParam.StartSpeed,
                                twoAxisCircularInterpolationParam.MaxSpeed,
                                twoAxisCircularInterpolationParam.AccTimeT,
                                twoAxisCircularInterpolationParam.DecTimeT,
                                twoAxisCircularInterpolationParam.AccTimeS,
                                twoAxisCircularInterpolationParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.ThreeAxisCircularInterpolation:
                        if (param is ThreeAxisCircularInterpolationCommandParam threeAxisCircularInterpolationParam)
                            return new ThreeAxisCircularInterpolationCommandResponse(ThreeAxisCircularInterpolation(threeAxisCircularInterpolationParam.Guids,
                                threeAxisCircularInterpolationParam.CoordinateSystemNo,
                                threeAxisCircularInterpolationParam.TargetPos,
                                threeAxisCircularInterpolationParam.CenterCircle,
                                threeAxisCircularInterpolationParam.ArcDirection,
                                threeAxisCircularInterpolationParam.MotionType,
                                threeAxisCircularInterpolationParam.StartSpeed,
                                threeAxisCircularInterpolationParam.MaxSpeed,
                                threeAxisCircularInterpolationParam.AccTimeT,
                                threeAxisCircularInterpolationParam.DecTimeT,
                                threeAxisCircularInterpolationParam.AccTimeS,
                                threeAxisCircularInterpolationParam.DecTimeS));
                        break;

                    case MotionControlCategoryBaseCmdIds.SetAxisMoveParameter:
                        if (param is SetAxisMoveParameterCommandParam setAxisMoveParameterParam)
                            return new SetAxisMoveParameterCommandResponse(SetAxisMoveParameter(setAxisMoveParameterParam.Guid,
                                setAxisMoveParameterParam.MotionForwardParamter,
                                setAxisMoveParameterParam.Motion2DParamter));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetInputState:
                        if (param is GetInputStateCommandParam getInputStateParam)
                            return new GetInputStateCommandResponse(GetInputState(getInputStateParam.IoChannel));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetOutputState:
                        if (param is GetOutputStateCommandParam getOutputStateParam)
                            return new GetOutputStateCommandResponse(GetOutputState(getOutputStateParam.IoChannel));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetInOutputState:
                        if (param is GetInOutputStateCommandParam getInOutputStateParam)
                            return new GetInOutputStateCommandResponse(GetInOutputState(getInOutputStateParam.Guid));
                        break;

                    case MotionControlCategoryBaseCmdIds.SetOutputState:
                        if (param is SetOutputStateCommandParam setOutputStateParam)
                            return new SetOutputStateCommandResponse(SetOutputState(setOutputStateParam.Guid, setOutputStateParam.IsHave));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetInputNum:
                        if (param is GetInputNumCommandParam getInputNumParam)
                            return new GetInputNumCommandResponse(GetInputNum(getInputNumParam.IoChannel));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetOutputNum:
                        if (param is GetOutputNumCommandParam getOutputNumParam)
                            return new GetOutputNumCommandResponse(GetOutputNum(getOutputNumParam.IoChannel));
                        break;

                    case MotionControlCategoryBaseCmdIds.GetInOutputNum:
                        if (param is GetInOutputNumCommandParam getInOutputNumParam)
                            return new GetInOutputNumCommandResponse(GetInOutputNum(getInOutputNumParam.Guid));
                        break;

                    case MotionControlCategoryBaseCmdIds.SetInOutputNum:
                        if (param is SetInOutputNumCommandParam setInOutputNumParam)
                            return new SetInOutputNumCommandResponse(SetInOutputNum(setInOutputNumParam.Guid, setInOutputNumParam.AnalogValue));
                        break;
                    default:
                        return base.execCmd(cmdID, param);
                }

                throw new ArgumentException($"不支持的命令或参数类型不匹配，cmdID:{cmdID}, paramType:{param?.GetType().FullName ?? "null"}");
            }
            #endregion

            #region IO接口定义方法
            /// <summary>
            /// 创建设备的通道名称
            /// </summary>
            /// <param name="eReadWriteMode">读写模式</param>
            /// <param name="bitno">端口号</param>
            /// <returns></returns>
            /// <exception cref="Exception"></exception>
            public static string CreateChannelID(AnalogStateReadWriteMode eReadWriteMode, ushort bitno)
            {
                switch (eReadWriteMode)
                {
                    case AnalogStateReadWriteMode.ReadWrite:
                        return ReadWriteModeConstStr.ReadWriteStr + bitno.ToString("000");
                    case AnalogStateReadWriteMode.ReadOnly:
                        return ReadWriteModeConstStr.ReadOnlyStr + bitno.ToString("000");
                    case AnalogStateReadWriteMode.WriteOnly:
                        return ReadWriteModeConstStr.WriteOnlyStr + bitno.ToString("000");
                    default:
                        throw new Exception();
                }
            }

            /// <summary>
            /// 解析通道名称获取通道号
            /// </summary>
            /// <param name="channelID"></param>
            /// <param name="eReadWriteMode">读写模式</param>
            /// <param name="bitno">端口号</param>
            /// <exception cref="Exception"></exception>
            public static void SplitChannelID(string channelID, out AnalogStateReadWriteMode eReadWriteMode, out ushort bitno)
            {
                string readWriteModeStr = channelID.Substring(0, 2);
                string channelIDStr = "";
                if(channelID.Length == 5)
                    channelIDStr = channelID.Substring(2, 3);
                else
                    channelIDStr = channelID.Substring(2, 2);

                switch (readWriteModeStr)
                    {
                        case ReadWriteModeConstStr.ReadOnlyStr:
                            eReadWriteMode = AnalogStateReadWriteMode.ReadOnly;
                            break;
                        case ReadWriteModeConstStr.WriteOnlyStr:
                            eReadWriteMode = AnalogStateReadWriteMode.WriteOnly;
                            break;
                        case ReadWriteModeConstStr.ReadWriteStr:
                            eReadWriteMode = AnalogStateReadWriteMode.ReadWrite;
                            break;
                        default:
                            throw new Exception();
                    }
                bitno = Convert.ToUInt16(channelIDStr);
            }

            private ChannelInfoList analogChannelList;
            private ChannelInfoList stateChannelList;


            protected override decimal _ReadAnlog(string channelID)
            {
                throw new NotImplementedException();
            }

            protected override void _WriteAnlog(string channelID, decimal value)
            {
                throw new NotImplementedException();
            }

            protected override bool _ReadState(string channelID)
            {
                SplitChannelID(channelID, out AnalogStateReadWriteMode eReadWriteMode, out ushort bitno);
                switch (eReadWriteMode)
                {
                    case AnalogStateReadWriteMode.ReadOnly:
                        return GetInputState(bitno);
                    case AnalogStateReadWriteMode.ReadWrite:
                        return GetOutputState(bitno);
                    default:
                        return false;
                }
            }

            protected override void _WriteState(string channelID, bool value)
            {
                SplitChannelID(channelID, out AnalogStateReadWriteMode eReadWriteMode, out ushort bitno);
                switch (eReadWriteMode)
                {
                    case AnalogStateReadWriteMode.ReadWrite:
                        GMC_MINI.DLL_WriteOutputBit(bitno, value ? 1 : 0);
                        break;
                    default:
                        break;
                }
            }

            protected override ChannelInfo _GetAnalogChannelInfo(string channelID)
            {
                return analogChannelList.Find(channelID);
            }

            protected override ChannelInfo _GetStateChannelInfo(string channelID)
            {
                return stateChannelList.Find(channelID);
            }

            protected override ChannelInfoList _GetAnalogChannelInfos()
            {
                return analogChannelList;
            }

            protected override ChannelInfoList _GetStateChannelInfos()
            {
                return stateChannelList;
            }
            #endregion
        }
    }
}
