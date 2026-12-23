
namespace GKG
{
    /// <summary>
    /// 逻辑功能头组信息
    /// </summary>
    public class LogicFuncHeadGroupInfo
    {
        /// <summary>
        /// 功能头组ID
        /// </summary>
        public GroupID GroupId { get; set; }
        /// <summary>
        /// 功能头组名称
        /// </summary>
        public string GroupName { get; set; } = "";
        /// <summary>
        /// 是否自动选择功能头
        /// </summary>
        public bool AutoSelect { get; set; }
    }
    /// <summary>
    /// 逻辑功能头组信息列表
    /// </summary>
    public class LogicFuncHeadGroupInfoList : List<LogicFuncHeadGroupInfo>
    {

    }
}
