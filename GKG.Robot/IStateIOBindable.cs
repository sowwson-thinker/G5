using Griffins.ImeIOT.Generic.ElectronicControl;
using System;
using System.Collections.Generic;

namespace GKG.Robot
{
    /// <summary>
    /// 可绑定状态量 IO 的设备控制指令执行对象。
    /// 驱动创建时由电器管理器绑定 IO 实例，IO 控制指令直接从驱动里取，不再单独查询。
    /// </summary>
    public interface IStateIOBindable
    {
        /// <summary>
        /// 绑定状态量 IO 实例
        /// </summary>
        /// <param name="stateIOInstances">状态量 IO 实例（key 为平台 IO 点位 GUID）</param>
        void SetStateIOInstances(Dictionary<Guid, IStateReadWrite> stateIOInstances);
    }
}
