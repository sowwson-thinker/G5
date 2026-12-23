using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 【轨迹模板】模板管理节点
    /// 对应 V2：离线编程数据 / 【轨迹模板】/ 模板列表
    /// </summary>
    public class TemplateManagement
    {
        /// <summary>
        /// 模板列表
        /// </summary>
        public TemplateList Templates { get; set; } = new TemplateList();

        /// <summary>
        /// 按模板ID取模板
        /// </summary>
        /// <param name="templateId">模板ID</param>
        /// <returns>找到的模板，未找到返回 null</returns>
        public Template Find(TemplateID templateId)
        {
            return this.Templates.Find(templateId);
        }

        /// <summary>
        /// 按模板放置点ID取模板
        /// </summary>
        /// <param name="templatePlacePointId">模板放置点ID</param>
        /// <returns>找到的模板，未找到返回 null</returns>
        public Template Find(TemplatePlacePointId templatePlacePointId)
        {
            return this.Templates.Find(new TemplateID(templatePlacePointId.ToString()));
        }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static TemplateManagement FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<TemplateManagement>(json);
        }

        public static TemplateManagement FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<TemplateManagement>(data);
        }
    }
}
