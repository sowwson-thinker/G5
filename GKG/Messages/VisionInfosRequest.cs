using Griffins;
using Griffins.PF;

namespace GKG
{
    /// <summary>
    /// AxisInfos 请求消息，获取轴列表信息
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class VisionInfosRequest : MutualInfoBase
    {
        /// <summary>
        /// 互斥消息种类ID。
        /// </summary>
        public static readonly GriffinsInfoKindID InfoKindID = new GriffinsInfoKindID("{B537CB47-EA98-4274-BA29-38E136EA8510}");

        /// <summary>
        /// 创建空消息实例，供反序列化使用。
        /// </summary>
        public VisionInfosRequest()
        {

        }
    }
}
