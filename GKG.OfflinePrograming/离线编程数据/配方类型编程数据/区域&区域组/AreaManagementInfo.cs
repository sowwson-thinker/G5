namespace GKG
{
    /// <summary>
    /// 区域管理信息
    /// 对应 V2：【区域管理】/ 区域管理信息
    /// 也是「模板 → 子区域管理信息」的结构（两者数据结构一致），
    /// 由此形成区域与模板的互相嵌套
    /// </summary>
    public class AreaManagementInfo
    {
        /// <summary>
        /// 区域列表
        /// </summary>
        public AreaList AreaList { get; set; } = new AreaList();

        /// <summary>
        /// 【区域编辑信息】
        /// </summary>
        public AreaEditInfo AreaEditInfo { get; set; } = new AreaEditInfo();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static AreaManagementInfo FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<AreaManagementInfo>(json);
        }

        public static AreaManagementInfo FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<AreaManagementInfo>(data);
        }
    }

    /// <summary>
    /// 区域编辑信息
    /// 对应 V2：【区域管理】/ 区域管理信息 / 【区域编辑信息】
    /// </summary>
    public class AreaEditInfo
    {
        /// <summary>
        /// 区域产生方式
        /// </summary>
        public PlacePTGenMode AreaGenMode { get; set; } = PlacePTGenMode.Custom;
    }
}
