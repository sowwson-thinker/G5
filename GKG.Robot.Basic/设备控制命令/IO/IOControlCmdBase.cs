using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using System;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// IO 控制指令基类。
    /// IO 实例由驱动创建时绑定（见 DevControlCmdExecutorCreator.CreateRobotDriver），指令直接从这里取，不再单独查询平台。
    /// </summary>
    internal abstract class IOControlCmdBase
    {
        /// <summary>
        /// 驱动绑定的状态量 IO 实例（key 为平台 IO 点位 GUID）
        /// </summary>
        private readonly Dictionary<Guid, IStateReadWrite> _ioInstances;

        protected IOControlCmdBase(Dictionary<Guid, IStateReadWrite> ioInstances)
        {
            _ioInstances = ioInstances ?? new Dictionary<Guid, IStateReadWrite>();
        }

        /// <summary>
        /// 校验并取指令参数（类型不匹配统一抛异常，不再静默返回）
        /// </summary>
        /// <typeparam name="T">期望的参数类型</typeparam>
        /// <param name="param">实际传入的参数</param>
        /// <param name="cmdID">指令ID（用于异常信息）</param>
        /// <returns>转换后的参数</returns>
        protected static T RequireParam<T>(DevControlCmd_Param_Base param, string cmdID) where T : DevControlCmd_Param_Base
        {
            if (param is T typedParam)
            {
                return typedParam;
            }

            throw new InvalidOperationException($"执行{cmdID}指令但参数类型不匹配（实际：{param?.GetType().Name ?? "null"}）");
        }

        /// <summary>
        /// 按点位 GUID 取 IO 读写对象
        /// </summary>
        /// <param name="ioGuid">IO 点位 GUID</param>
        /// <returns>IO 读写对象</returns>
        protected IStateReadWrite GetIO(Guid ioGuid)
        {
            if (ioGuid == Guid.Empty)
            {
                throw new InvalidOperationException("未配置 IO 点位 ID");
            }

            if (_ioInstances.TryGetValue(ioGuid, out IStateReadWrite? io) && io != null)
            {
                return io;
            }

            throw new InvalidOperationException($"驱动未绑定 IO 点位：{ioGuid}（当前驱动共绑定 {_ioInstances.Count} 个点位）");
        }
    }
}
