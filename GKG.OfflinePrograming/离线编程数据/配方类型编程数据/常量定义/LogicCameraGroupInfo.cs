namespace GKG
{
    /// <summary>
    /// 逻辑相机组单项
    /// 对应 V2：【方案】/ 逻辑相机组信息列表 / 逻辑相机组信息
    /// </summary>
    public class LogicCameraGroupInfo
    {
        /// <summary>
        /// 逻辑相机组ID
        /// </summary>
        public GroupID GroupId { get; set; }
        /// <summary>
        /// 逻辑相机组名称
        /// </summary>
        public string GroupName { get; set; } = "";
        /// <summary>
        /// 是否自动选择
        /// 表示是否在机台通过计算执行效率自动选择使用哪个相机
        /// </summary>
        public bool AutoSelect { get; set; }
    }
    /// <summary>
    /// 逻辑相机组信息列表
    /// </summary>
    public class LogicCameraGroupInfoList : List<LogicCameraGroupInfo>
    {
        /// <summary>
        /// 按组ID取逻辑相机组信息
        /// </summary>
        /// <param name="groupId">逻辑相机组ID</param>
        /// <returns>找到的逻辑相机组信息，未找到返回 null</returns>
        public LogicCameraGroupInfo Find(GroupID groupId)
        {
            return this.Find((x) => { return x.GroupId == groupId; });
        }
    }
}
