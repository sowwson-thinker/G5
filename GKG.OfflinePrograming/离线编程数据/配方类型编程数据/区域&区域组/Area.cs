using GF_Gereric;
using Griffins;

namespace GKG
{
    #region 区域 & 区域管理信息
    /// <summary>
    /// 单个加工区域
    /// 对应 V2：【区域管理】/ 区域管理信息 / 区域列表 / 区域
    /// 区域与模板互相嵌套：区域 → 自定义模板（类型为模板，每个区域只有一个）
    /// </summary>
    public class Area
    {
        /// <summary>
        /// 区域ID
        /// </summary>
        public AreaId AreaId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string AreaName { get; set; } = "";
        /// <summary>
        /// 顺序序号
        /// 缺省情况根据顺序序号来顺序执行，序号小的先执行，大的后执行
        /// </summary>
        public int SortIndex { get; set; }
        /// <summary>
        /// 区域基准点
        /// </summary>
        public RefPoint RefPoint { get; set; } = new RefPoint();
        /// <summary>
        /// 自定义模板
        /// 类型为模板，每个区域只有一个；为 null 表示该区域没有自定义模板
        /// </summary>
        public Template? CustomTemplate { get; set; }
        /// <summary>
        /// 模板放置
        /// </summary>
        public TemplatePlace TemplatePlace { get; set; } = new TemplatePlace();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static Area FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<Area>(json);
        }

        public static Area FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<Area>(data);
        }
    }

    /// <summary>
    /// 区域列表
    /// </summary>
    public class AreaList : List<Area>
    {
        /// <summary>
        /// 按区域ID取区域
        /// </summary>
        /// <param name="areaId">区域ID</param>
        /// <returns>找到的区域，未找到返回 null</returns>
        public Area Find(AreaId areaId)
        {
            return this.Find((x) => { return x.AreaId == areaId; });
        }
    }

    /// <summary>
    /// 区域唯一标识ID
    /// </summary>
    [Serializable]
    public struct AreaId : IDBValueConvert, IGriffinsCode, IComparable<AreaId>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 AreaId 实例
        /// </summary>
        /// <param name="id">字符串标识</param>
        public AreaId(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 空/未知区域ID
        /// </summary>
        public readonly static AreaId Unknown = new AreaId(string.Empty);

        /// <summary>
        /// 返回字符串形式ID
        /// </summary>
        public override string ToString()
        {
            return id;
        }

        /// <summary>
        /// 字符串转为AreaId
        /// </summary>
        public static AreaId Parse(string val)
        {
            return new AreaId(val);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is AreaId))
                return false;
            return this == (AreaId)obj;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public static bool operator ==(AreaId a, AreaId b)
        {
            if (((object)a != null) && ((object)b != null))
                return string.Compare(a.id, b.id, true) == 0;
            else if (((object)a == null) && ((object)b == null))
                return true;
            return false;
        }

        public static bool operator !=(AreaId a, AreaId b)
        {
            return !(a == b);
        }

        #region IDBValueConvert
        void IDBValueConvert.FromDBDataObject(object dbDataObject)
        {
            if (dbDataObject is string)
                this.id = dbDataObject as string;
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

        #region IGriffinsCode
        void IGriffinsCode.ParseFrom(string val)
        {
            this.id = val;
        }

        string IGriffinsCode.ToStrCode()
        {
            return this.ToString();
        }
        #endregion

        #region IComparable<AreaId>
        int IComparable<AreaId>.CompareTo(AreaId other)
        {
            return this.id.CompareTo(other.id);
        }
        #endregion

        #region IJsonValueConvert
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
    #endregion
}
