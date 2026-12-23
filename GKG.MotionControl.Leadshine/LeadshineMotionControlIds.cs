namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 雷赛驱动标识。
    /// <para>TODO(合并时)：把 CardId / Name 同步到 GKG.ElectronicControl 的
    /// <c>MorionControlCardIDs</c> 与 <c>MotionControlDriverNames</c>，此处保留本地常量以便插件独立编译。</para>
    /// </summary>
    public static class LeadshineMotionControlIds
    {
        /// <summary>运控卡 GUID（插件内唯一标识）。</summary>
        public const string CardId = "{0D71FEED-C9B2-4F97-B009-3285A34FB7F7}";

        /// <summary>驱动显示名称。</summary>
        public const string Name = "Leadshine";
    }
}
