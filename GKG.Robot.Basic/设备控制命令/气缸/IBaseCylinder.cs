using GF_Gereric;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic.DevControlCmd;
using System;
using System.Collections.Generic;
using System.Threading;

namespace GKG.Robot
{
    /// <summary>
    /// 气缸接口。
    /// 气缸不直接操控 IO：所有 IO 读写都通过气缸内部的 <see cref="IDevControlCmdExecutor"/> 下发
    /// IO 控制指令（SetIOOutput / GetIOInput / WaitIOInput）完成。
    /// </summary>
    public interface IBaseCylinder
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="initCfg">初始化配置（<see cref="CylinderOptions"/> 的 JSON 字节）</param>
        void Init(byte[] initCfg);

        /// <summary>
        /// 伸出
        /// </summary>
        /// <returns>是否在超时前到达伸出位</returns>
        bool Stretch();

        /// <summary>
        /// 缩回
        /// </summary>
        /// <returns>是否在超时前到达缩回位</returns>
        bool Retract();

        /// <summary>
        /// 伸出完成事件
        /// </summary>
        event EventHandler? StretchFinished;

        /// <summary>
        /// 缩回完成事件
        /// </summary>
        event EventHandler? RetractFinished;

        /// <summary>
        /// 气缸状态
        /// </summary>
        ECylinderPosType CylinderPosType { get; }
    }

    /// <summary>
    /// 气缸配置。
    /// 在平台气缸参数 <see cref="CylinderInitParameters"/> 基础上，补充脉冲阀与到位电平两项。
    /// </summary>
    public class CylinderOptions : CylinderInitParameters
    {
        /// <summary>
        /// 双电控脉冲阀脉冲时长(ms)：0 表示电平保持（持续输出）；大于 0 表示输出该时长后断开两个线圈，靠阀芯自锁保持位置
        /// </summary>
        public int PulseTimeMs { get; set; } = 0;

        /// <summary>
        /// 到位信号有效电平：读到该电平表示该方向已到位（默认 true，即高电平到位）
        /// </summary>
        public bool InPosLevel { get; set; } = true;
    }

    /// <summary>
    /// 气缸基类。
    /// IO 点位 GUID 在创建气缸对象时由调用方传入，气缸据此向电器管理器申请
    /// 只绑 IO 点位、不绑轴的 IO 指令执行器，后续读写全部走 IO 控制指令。
    /// </summary>
    public abstract class CylinderBaseClass : IBaseCylinder
    {
        #region 常量

        /// <summary>
        /// 单条 IO 指令的执行超时(ms)
        /// </summary>
        protected const int IOCmdTimeoutMs = 3000;

        #endregion

        #region 受保护字段

        protected CylinderOptions? initParameters;

        #endregion

        #region 私有字段

        /// <summary>
        /// 气缸 IO 点位 GUID（顺序：控制点位在前、限位点位在后，由具体气缸类型决定）
        /// </summary>
        private readonly List<Guid> ioGuids;

        /// <summary>
        /// 子机械模组别名（创建 IO 指令执行器时传给电器管理器，平台会校验非空）
        /// </summary>
        private readonly SubMMAlias subMMAlias;

        /// <summary>
        /// IO 指令执行器（只绑 IO 点位、不绑轴）
        /// </summary>
        private IDevControlCmdExecutor? executor;

        /// <summary>
        /// 执行器创建锁
        /// </summary>
        private readonly object executorLock = new object();

        #endregion

        #region 构造函数

        /// <summary>
        /// 创建气缸对象
        /// </summary>
        /// <param name="subMMAlias">子机械模组别名（不能为空，执行器初始化时平台会校验）</param>
        /// <param name="ioGuids">气缸 IO 点位 GUID（顺序见各气缸类型说明）</param>
        /// <param name="expectedCount">该气缸类型需要的 IO 点位总数</param>
        /// <param name="controlCount">前几个点位是控制线圈（其余为限位）</param>
        protected CylinderBaseClass(SubMMAlias subMMAlias, IEnumerable<Guid> ioGuids, int expectedCount, int controlCount)
        {
            // SubMMAlias 是结构体，不能用 null 判断；平台 Init 会拒绝 Unknown/空别名
            if (subMMAlias.Equals(SubMMAlias.Unknown) || string.IsNullOrEmpty(subMMAlias.ToString()))
            {
                throw new ArgumentException($"{GetType().Name} 需要有效的子机械模组别名（不能为空或 Unknown）", nameof(subMMAlias));
            }

            if (ioGuids == null)
            {
                throw new ArgumentNullException(nameof(ioGuids));
            }

            List<Guid> guids = new List<Guid>(ioGuids);
            if (guids.Count != expectedCount)
            {
                throw new ArgumentException($"{GetType().Name} 需要 {expectedCount} 个 IO 点位 GUID，实际传入 {guids.Count} 个", nameof(ioGuids));
            }

            // 控制线圈必须配置；限位允许为空（未接传感器时不做到位检测）
            for (int i = 0; i < controlCount; i++)
            {
                if (guids[i] == Guid.Empty)
                {
                    throw new ArgumentException($"{GetType().Name} 的第 {i + 1} 个控制点位 GUID 不能为空", nameof(ioGuids));
                }
            }

            this.subMMAlias = subMMAlias;
            this.ioGuids = guids;
        }

        #endregion

        #region 公有属性

        public ECylinderPosType CylinderPosType => _GetCylinderPosType();

        #endregion

        #region 公有事件

        public event EventHandler? StretchFinished;
        public event EventHandler? RetractFinished;

        #endregion

        #region 公有方法

        public virtual void Init(byte[] initCfg)
        {
            initParameters = JsonObjConvert.FromJSonBytes<CylinderOptions>(initCfg);
        }

        public abstract bool Stretch();

        public abstract bool Retract();

        #endregion

        #region 受保护属性

        /// <summary>
        /// 气缸 IO 点位 GUID（顺序：控制点位在前、限位点位在后）
        /// </summary>
        protected IReadOnlyList<Guid> IOGuids => ioGuids;

        /// <summary>
        /// 气缸配置（未调用 Init 时抛异常，避免延时参数静默取默认值）
        /// </summary>
        protected CylinderOptions Parameters
        {
            get
            {
                if (initParameters == null)
                {
                    throw new InvalidOperationException($"{GetType().Name} 未初始化，请先调用 Init 传入气缸初始化参数");
                }

                return initParameters;
            }
        }

        /// <summary>
        /// 气缸动作超时(ms)
        /// </summary>
        protected int CylinderDelay => Parameters.CylinderDelay > 0 ? Parameters.CylinderDelay : 100;

        /// <summary>
        /// 到位信号有效电平
        /// </summary>
        protected bool InPosLevel => Parameters.InPosLevel;

        /// <summary>
        /// 双电控脉冲阀脉冲时长(ms)，0 表示电平保持
        /// </summary>
        protected int PulseTimeMs => Parameters.PulseTimeMs > 0 ? Parameters.PulseTimeMs : 0;

        /// <summary>
        /// IO 指令执行器：首次发指令时按创建气缸时传入的 IO 点位 GUID 申请，
        /// IO 实例随驱动一起创建，后续读写直接用驱动上绑定的实例。
        /// </summary>
        protected IDevControlCmdExecutor Executor
        {
            get
            {
                if (executor != null)
                {
                    return executor;
                }

                lock (executorLock)
                {
                    if (executor == null)
                    {
                        executor = DevControlCmdExecutorCreator.CreateRobotDriver(
                            new List<Guid>(),
                            new List<Guid>(ioGuids),
                            DevControlCmdExecutorCategoryIDs.CategoryBase,
                            subMMAlias,
                            null!,
                            "气缸未配置 IO 点位",
                            "获取气缸 IO 指令执行器无返回结果",
                            "电器管理器返回的气缸 IO 指令执行器为空");
                    }
                }

                return executor;
            }
        }

        #endregion

        #region 受保护方法

        protected void OnStretchFinished()
        {
            StretchFinished?.Invoke(this, EventArgs.Empty);
        }

        protected void OnRetractFinished()
        {
            RetractFinished?.Invoke(this, EventArgs.Empty);
        }

        protected abstract ECylinderPosType _GetCylinderPosType();

        /// <summary>
        /// 双电控脉冲阀：输出脉冲时长后断开两个线圈（靠阀芯自锁保持位置）。
        /// 脉冲时长为 0 时不做任何处理，保持电平输出。
        /// </summary>
        /// <param name="onControlGuid">当前得电的线圈</param>
        /// <param name="offControlGuid">另一个线圈</param>
        protected void PulseControlCoils(Guid onControlGuid, Guid offControlGuid)
        {
            int pulseTimeMs = PulseTimeMs;
            if (pulseTimeMs <= 0)
            {
                return;
            }

            Thread.Sleep(pulseTimeMs);
            WriteIO(onControlGuid, false);
            WriteIO(offControlGuid, false);
        }

        /// <summary>
        /// 写一个 IO 输出点位（下发 SetIOOutput 指令）
        /// </summary>
        /// <param name="ioGuid">IO 点位 GUID</param>
        /// <param name="level">输出电平</param>
        protected void WriteIO(Guid ioGuid, bool level)
        {
            Executor.ExecCmd(DevControlCmdIDs.SetIOOutput, new SetIOOutput_Param
            {
                IOGuid = ioGuid,
                Level = level
            }, IOCmdTimeoutMs);
        }

        /// <summary>
        /// 读一个 IO 输入点位（下发 GetIOInput 指令）
        /// </summary>
        /// <param name="ioGuid">IO 点位 GUID</param>
        /// <returns>读到的输入电平</returns>
        protected bool ReadIO(Guid ioGuid)
        {
            if (ioGuid == Guid.Empty)
            {
                throw new InvalidOperationException($"{GetType().Name} 未配置该方向的到位信号，无法判断气缸位置");
            }

            DevControlCmd_Response_Base response = Executor.ExecCmd(DevControlCmdIDs.GetIOInput, new GetIOInput_Param
            {
                IOGuid = ioGuid
            }, IOCmdTimeoutMs);

            if (response is GetIOInput_Response getIOInput_Response)
            {
                return getIOInput_Response.Level;
            }

            throw new InvalidOperationException($"读取 IO 点位 {ioGuid} 返回的响应类型不正确（实际：{response?.GetType().Name ?? "null"}）");
        }

        /// <summary>
        /// 等一个 IO 输入点位到达指定电平（下发 WaitIOInput 指令，等待逻辑在指令内部，超时返回 false）
        /// </summary>
        /// <param name="ioGuid">IO 点位 GUID（为空表示该方向不检测到位）</param>
        /// <param name="level">期望电平</param>
        /// <param name="timeoutMs">等待超时(ms)</param>
        /// <returns>是否在超时前等到期望电平</returns>
        protected bool WaitIO(Guid ioGuid, bool level, int timeoutMs)
        {
            // 未配置该方向到位信号时不做检测，兼容还没接传感器的调试阶段
            if (ioGuid == Guid.Empty)
            {
                return true;
            }

            int waitTimeoutMs = timeoutMs > 0 ? timeoutMs : 100;

            DevControlCmd_Response_Base response = Executor.ExecCmd(DevControlCmdIDs.WaitIOInput, new WaitIOInput_Param
            {
                IOGuid = ioGuid,
                Level = level,
                TimeoutMs = waitTimeoutMs
            }, waitTimeoutMs + IOCmdTimeoutMs);

            if (response is WaitIOInput_Response waitIOInput_Response)
            {
                return waitIOInput_Response.IsMatched;
            }

            throw new InvalidOperationException($"等待 IO 点位 {ioGuid} 返回的响应类型不正确（实际：{response?.GetType().Name ?? "null"}）");
        }

        #endregion
    }

    /// <summary>
    /// 气缸工厂
    /// </summary>
    public static class CylinderFactory
    {
        #region 公有方法

        /// <summary>
        /// 创建气缸对象
        /// </summary>
        /// <param name="cylinderType">气缸类型</param>
        /// <param name="subMMAlias">子机械模组别名（气缸申请 IO 指令执行器时用，不能为空）</param>
        /// <param name="ioGuids">气缸 IO 点位 GUID（顺序：控制点位在前、限位点位在后，见各气缸类型说明）</param>
        /// <returns>气缸对象</returns>
        public static IBaseCylinder CreateCylinder(ECylinderType cylinderType, SubMMAlias subMMAlias, params Guid[] ioGuids)
        {
            switch (cylinderType)
            {
                case ECylinderType.SingleControlSingleLimit:
                    return new SingleActSigleLimCy(subMMAlias, ioGuids);
                case ECylinderType.SingleControlDoubleLimit:
                    return new SingleActDualLimCy(subMMAlias, ioGuids);
                case ECylinderType.DoubleControlSingleLimit:
                    return new DualActSingleLimCy(subMMAlias, ioGuids);
                case ECylinderType.DoubleControlDoubleLimit:
                    return new DualActDualLimCy(subMMAlias, ioGuids);
                default:
                    throw new ArgumentOutOfRangeException(nameof(cylinderType), cylinderType, null);
            }
        }

        #endregion
    }
}
