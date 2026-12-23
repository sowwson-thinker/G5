using GF_Gereric;
using Griffins;

namespace GKG
{
    /// <summary>
    /// 单模板完整数据
    /// 对应 V2：【轨迹模板】/ 模板列表 / 模板
    /// 注意：V2 已移除「模板类型ID」，改为由「器件类型模板库」的器件类型ID 关联
    /// </summary>
    public class Template
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public TemplateID TemplateId { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string TemplateName { get; set; } = "";

        /// <summary>
        /// 模板基准点
        /// 模板基准点坐标为相对模板区域的坐标原点的坐标；
        /// 模板基准点用于指定在放置模板时，模板基准点和放置位置重合，
        /// 这样的话，模板的工作轨迹的坐标就要使用模板基准点作为原点来做坐标变换
        /// </summary>
        public RefPoint TemplateBasePoint { get; set; } = new RefPoint();

        /// <summary>
        /// 区块编程
        /// </summary>
        public BlockPrograming BlockPrograming { get; set; } = new BlockPrograming();

        /// <summary>
        /// 子区域管理信息
        /// 数据结构和区域管理信息一致；由此形成
        /// 「区域 → 自定义模板 → 子区域管理信息 → 子区域 → 自定义模板 …」的互相嵌套
        /// </summary>
        public AreaManagementInfo SubAreaManagementInfo { get; set; } = new AreaManagementInfo();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static Template FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<Template>(json);
        }

        public static Template FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<Template>(data);
        }
    }

    /// <summary>
    /// 模板列表
    /// </summary>
    public class TemplateList : List<Template>
    {
        /// <summary>
        /// 按模板ID取模板
        /// </summary>
        /// <param name="templateId">模板ID</param>
        /// <returns>找到的模板，未找到返回 null</returns>
        public Template Find(TemplateID templateId)
        {
            return this.Find((x) => { return x.TemplateId == templateId; });
        }
    }

    /// <summary>
    /// 模板ID
    /// </summary>
    [Serializable]
    public struct TemplateID : IDBValueConvert, IGriffinsCode, IComparable<TemplateID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 TemplateID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public TemplateID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static TemplateID Unknown = new TemplateID(string.Empty);

        /// <summary>
        /// 返回 TemplateID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>TemplateID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为TemplateID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的TemplateID</returns>
        public static TemplateID Parse(string val)
        {
            return new TemplateID(val);
        }
        /// <summary>
        /// 确定指定的TemplateID是否等于当前的TemplateID
        /// </summary>
        /// <param name="obj">与当前的TemplateID比较的TemplateID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is TemplateID))
                return false;
            return (this == (TemplateID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 TemplateID 的哈希代码</returns>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        /// <summary>
        /// 比较两个TemplateID是否相等。
        /// </summary>
        /// <param name="a">要比较的TemplateID a</param>
        /// <param name="b">要比较的TemplateID b</param>
        /// <returns>true:相等，false: 不等</returns>
        public static bool operator ==(TemplateID a, TemplateID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个TemplateID是否不等。
        /// </summary>
        /// <param name="a">要比较的TemplateID a</param>
        /// <param name="b">要比较的TemplateID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(TemplateID a, TemplateID b)
        {
            return (!(a == b));
        }

        #region IDBValueConvert 成员

        void IDBValueConvert.FromDBDataObject(object dbDataObject)
        {
            if (dbDataObject is string)
                this.id = (dbDataObject as string);
            else
                throw new PFException(PFExceptionErrorID.DBFieldCastException, this.GetType().ToString());

        }

        object IDBValueConvert.ToDbDataObject(Type dbDataType)
        {
            if (dbDataType.Equals(typeof(string)))
                return ToString();
            else
                throw new PFException(PFExceptionErrorID.DBFieldCastException, this.GetType().ToString());
        }

        #endregion

        #region IGriffinsCode 成员

        void IGriffinsCode.ParseFrom(string val)
        {
            this.id = val;
        }
        /// <summary>
        /// 转换成字符串方式表示的编码
        /// </summary>
        /// <returns>字符串方式表示的编码</returns>
        string IGriffinsCode.ToStrCode()
        {
            return this.ToString();
        }

        #endregion

        #region IComparable<TemplateID> 成员

        int IComparable<TemplateID>.CompareTo(TemplateID other)
        {
            return this.id.CompareTo(other.id);
        }

        #endregion

        #region IJsonValueConvert 成员

        void IJsonValueConvert.FromJsonDataObject(string jsonDataObject)
        {
            this.id = jsonDataObject;
        }

        string IJsonValueConvert.ToJsonDataObject()
        {
            return this.ToString();
        }

        #endregion
    }
}
