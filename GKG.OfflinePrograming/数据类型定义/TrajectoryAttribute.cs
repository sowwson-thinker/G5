namespace GKG
{
    /// <summary>
    /// 轨迹属性（轨迹属性ID + 属性值列表）
    /// 原定义在「设备配方参数\FuncHead.cs」中，V2 里物理功能头已改用「所属轨迹布尔表达式」，
    /// 本类型仅保留给轨迹的兼容反序列化模型使用
    /// </summary>
    public class TrajectoryAttribute
    {
        /// <summary>
        /// 轨迹属性ID
        /// </summary>
        public TrajectoryAttriID TrajectoryAttriID { get; set; }
        /// <summary>
        /// 轨迹属性值列表
        /// </summary>
        public List<string> TrajectoryAttriValues { get; set; } = new List<string>();
    }
}
