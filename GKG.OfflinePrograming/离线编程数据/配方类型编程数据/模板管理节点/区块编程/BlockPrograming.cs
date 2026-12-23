using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 区块编程
    /// 对应 V2：模板 / 区块编程
    /// 注意：区块级轨迹配方参数、编程指令工作流已按 V2 上移到配方类型编程数据集中管理
    /// </summary>
    public class BlockPrograming
    {
        /// <summary>
        /// 检测/定位点 —— Mark点
        /// </summary>
        public MarkPoint Mark { get; set; } = new MarkPoint();

        /// <summary>
        /// 检测/定位点 —— 检测点
        /// </summary>
        public DetectPoint Detect { get; set; } = new DetectPoint();

        /// <summary>
        /// 工作轨迹（轨迹列表）
        /// 轨迹单独定义，可以在编程指令中复用；编程指令使用轨迹时，只需要指定轨迹ID
        /// </summary>
        public TrajectoryList WorkingTrajList { get; set; } = new TrajectoryList();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static BlockPrograming FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<BlockPrograming>(json);
        }

        public static BlockPrograming FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<BlockPrograming>(data);
        }
    }
}
