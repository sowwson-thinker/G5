using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.PF;

namespace GKG
{
    /// <summary>
    /// 根据IO状态量ID列表返回对应的状态量实例列表。
    /// </summary>
    public class StateIOInstancesByIdsResponse : MutualInfoResponseBase
    {
        /// <summary>
        /// IO状态量实例列表。
        /// </summary>
        public Dictionary<Guid, IStateReadWrite> StateIOInstances { get; set; } = new Dictionary<Guid, IStateReadWrite>();
    }
}
