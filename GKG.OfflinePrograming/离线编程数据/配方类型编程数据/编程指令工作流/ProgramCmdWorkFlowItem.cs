namespace GKG
{
    /// <summary>
    /// 编程指令工作流（集中在配方类型编程数据里，不再内嵌在模板中）
    /// 对应 V3：配方类型编程数据 / 【编程指令工作流列表】/ 编程指令工作流
    /// V3 相对 V2 的调整：【轨迹属性值】从「配方类型编程数据」下移到本节点，
    /// 即轨迹属性随所属模板（或区域自定义模板）的工作流一起管理
    /// </summary>
    public class ProgramCmdWorkFlowItem
    {
        /// <summary>
        /// 模板ID（包含模板ID和子区域下的子模板ID）
        /// </summary>
        public TemplateID TemplateId { get; set; }

        /// <summary>
        /// 是否自定义模板（区域下的自定义模板）
        /// </summary>
        public bool IsCustomTemplate { get; set; }

        /// <summary>
        /// 所属区域ID
        /// 为自定义模板时有效
        /// </summary>
        public AreaId OwnerAreaId { get; set; }

        /// <summary>
        /// 【轨迹属性值】轨迹属性信息列表
        /// 本模板（或区域自定义模板）下各条轨迹的属性值
        /// </summary>
        public TrajAttrValueInfoList TrajAttrValues { get; set; } = new TrajAttrValueInfoList();

        /// <summary>
        /// 编程指令工作流数据
        /// </summary>
        public ProgramCmdWorkFlow WorkFlowData { get; set; } = new ProgramCmdWorkFlow();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static ProgramCmdWorkFlowItem FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<ProgramCmdWorkFlowItem>(json);
        }

        public static ProgramCmdWorkFlowItem FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<ProgramCmdWorkFlowItem>(data);
        }
    }

    /// <summary>
    /// 编程指令工作流列表
    /// </summary>
    public class ProgramCmdWorkFlowItemList : List<ProgramCmdWorkFlowItem>
    {
        /// <summary>
        /// 按模板ID取编程指令工作流
        /// </summary>
        /// <param name="templateId">模板ID（包含模板ID和子区域下的子模板ID）</param>
        /// <returns>找到的工作流，未找到返回 null</returns>
        public ProgramCmdWorkFlowItem Find(TemplateID templateId)
        {
            return this.Find((x) => { return x.TemplateId == templateId; });
        }
    }
}
