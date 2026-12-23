namespace GKG
{
    /// <summary>
    /// 轨迹属性信息
    /// 对应 V2：配方类型编程数据 / 【轨迹属性值】/ 轨迹属性信息列表 / 轨迹属性信息
    /// </summary>
    public class TrajAttrValueInfo
    {
        /// <summary>
        /// 轨迹ID（包含模板和子区域下子模板的轨迹）
        /// </summary>
        public TrajectoryID TrajId { get; set; }

        /// <summary>
        /// 轨迹属性值列表
        /// </summary>
        public TrajAttrValueList AttrValues { get; set; } = new TrajAttrValueList();
    }

    /// <summary>
    /// 轨迹属性值
    /// </summary>
    public class TrajAttrValue
    {
        /// <summary>
        /// 轨迹属性ID
        /// </summary>
        public TrajectoryAttriID AttrId { get; set; }

        /// <summary>
        /// 属性值
        /// </summary>
        public string Value { get; set; } = "";
    }

    /// <summary>
    /// 轨迹属性值列表
    /// </summary>
    public class TrajAttrValueList : List<TrajAttrValue>
    {
        /// <summary>
        /// 按轨迹属性ID取属性值
        /// </summary>
        /// <param name="attrId">轨迹属性ID</param>
        /// <returns>找到的属性值，未找到返回 null</returns>
        public TrajAttrValue Find(TrajectoryAttriID attrId)
        {
            return this.Find((x) => { return x.AttrId == attrId; });
        }
    }

    /// <summary>
    /// 轨迹属性信息列表
    /// 个性化的轨迹才需要定义
    /// </summary>
    public class TrajAttrValueInfoList : List<TrajAttrValueInfo>
    {
        /// <summary>
        /// 按轨迹ID取轨迹属性信息
        /// </summary>
        /// <param name="trajId">轨迹ID</param>
        /// <returns>找到的轨迹属性信息，未找到返回 null</returns>
        public TrajAttrValueInfo Find(TrajectoryID trajId)
        {
            return this.Find((x) => { return x.TrajId == trajId; });
        }
    }
}
