namespace GKG
{
    /// <summary>
    /// 区域设置信息
    /// 对应 V2：【方案】/ 区域配置方案列表 / 区域配置方案 / 区域设置信息列表 / 区域设置信息
    /// </summary>
    public class AreaCfgInfo
    {
        /// <summary>
        /// 区域ID（可以是区域ID和子区域ID）
        /// </summary>
        public AreaId AreaID { get; set; }

        /// <summary>
        /// 是否子区域
        /// </summary>
        public bool IsSubArea { get; set; }

        /// <summary>
        /// 所属模板ID
        /// 为子区域时有效
        /// </summary>
        public TemplateID OwnerTemplateId { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 执行顺序序号
        /// 根据顺序序号来顺序执行，序号小的先执行，大的后执行
        /// </summary>
        public int SortIndex { get; set; } = 0;

        /// <summary>
        /// 使用的逻辑功能头组ID
        /// 供模板直接定义的编程指令使用（不包含子区域）
        /// </summary>
        public GroupID LogicFuncHeadID { get; set; }

        /// <summary>
        /// 使用的逻辑相机组ID
        /// 供模板直接定义的编程指令使用（不包含子区域）
        /// </summary>
        public GroupID LogicCameraID { get; set; }
    }

    /// <summary>
    /// 区域设置信息列表
    /// </summary>
    public class AreaCfgInfoList : List<AreaCfgInfo>
    {
        /// <summary>
        /// 按区域ID取区域设置信息
        /// </summary>
        /// <param name="areaId">区域ID</param>
        /// <returns>找到的区域设置信息，未找到返回 null</returns>
        public AreaCfgInfo Find(AreaId areaId)
        {
            return this.Find((x) => { return x.AreaID == areaId; });
        }
    }
}
