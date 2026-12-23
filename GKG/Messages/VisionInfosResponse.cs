using Griffins.PF;

namespace GKG
{
    /// <summary>
    /// 响应信息
    /// </summary>
    /// <typeparam name="T">响应内容</typeparam>
    public class VisionInfosResponse : MutualInfoResponseBase
    {
        /// <summary>
        /// 轴信息列表
        /// </summary>
        public List<VisionInfomation> AxisInformations { get; set; } = new List<VisionInfomation>();
    }
}
