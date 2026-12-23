namespace GKG
{
    /// <summary>
    /// 轨迹属性键值映射项（属性值编码表中的一项）
    /// </summary>
    public class TrajAttrEnumItem
    {
        /// <summary>
        /// 值
        /// </summary>
        public string Value { get; set; } = "";
        /// <summary>
        /// 显示名称
        /// </summary>
        public string ShowName { get; set; } = "";
    }

    /// <summary>
    /// 属性值编码表
    /// </summary>
    public class TrajAttrEnumItemList : List<TrajAttrEnumItem>
    {
        /// <summary>
        /// 按值取编码表项
        /// </summary>
        /// <param name="value">值</param>
        /// <returns>找到的编码表项，未找到返回 null</returns>
        public TrajAttrEnumItem Find(string value)
        {
            return this.Find((x) => { return x.Value == value; });
        }
    }

    /// <summary>
    /// 轨迹属性
    /// </summary>
    public class TrajAttr
    {
        /// <summary>
        /// 轨迹属性ID
        /// </summary>
        public TrajectoryAttriID AttrId { get; set; }
        /// <summary>
        /// 轨迹属性名称
        /// </summary>
        public string AttrName { get; set; } = "";
        /// <summary>
        /// 属性值编码表
        /// </summary>
        public TrajAttrEnumItemList AttrEnumTable { get; set; } = new TrajAttrEnumItemList();
    }

    /// <summary>
    /// 轨迹属性定义（轨迹属性的集合）
    /// 对应 V2：数据类型定义 / 配方类型 / 轨迹属性定义
    /// 轨迹属性定义数据在界面上不出现，放在离线编程数据中的目的是实现离线编程数据的自我描述，
    /// 这个数据应该是配方类型插件中定义的，然后复制到这里来的
    /// </summary>
    public class TrajAttrDefine : List<TrajAttr>
    {
        /// <summary>
        /// 按轨迹属性ID取轨迹属性
        /// </summary>
        /// <param name="attrId">轨迹属性ID</param>
        /// <returns>找到的轨迹属性，未找到返回 null</returns>
        public TrajAttr Find(TrajectoryAttriID attrId)
        {
            return this.Find((x) => { return x.AttrId == attrId; });
        }
    }
}
