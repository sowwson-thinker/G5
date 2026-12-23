using GF_Gereric;
using Griffins;

namespace GKG
{
    public class TemplatePlacePoint
    {
        /// <summary>
        /// 模板放置点ID
        /// </summary>
        public TemplatePlacePointId TemplatePlacePointID { get; set; }
        /// <summary>
        /// 模板放置点名称
        /// </summary>
        public string Name { get; set; } = "";
        /// <summary>
        /// 模板放置位置
        /// </summary>
        public RefPoint PlacePoint = new RefPoint();
        /// <summary>
        /// 模板ID（引用【轨迹模板】中的模板）
        /// </summary>
        public TemplateID TemplateId { get; set; }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static TemplatePlacePoint FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<TemplatePlacePoint>(json);
        }

        public static TemplatePlacePoint FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<TemplatePlacePoint>(data);
        }
    }
    /// <summary>
    /// 放置点产生方式
    /// </summary>
    public enum PlacePTGenMode
    {
        /// <summary>
        /// 自定义
        /// </summary>
        Custom,
        /// <summary>
        /// 一维矩阵
        /// </summary>
        OneDMatrix,
        /// <summary>
        /// 二维矩阵
        /// </summary>
        TwoDMatrix,
    }
    /// <summary>
    /// 模板放置点列表
    /// </summary>
    public class TemplatePlacePointList : List<TemplatePlacePoint>
    {

    }

    /// <summary>
    /// 模板放置
    /// </summary>
    public class TemplatePlace
    {
        /// <summary>
        /// 模板放置点列表
        /// </summary>
        public TemplatePlacePointList TemplatePlacePoints { get; set; } = new TemplatePlacePointList();
        /// <summary>
        /// 模板放置点生成方式
        /// </summary>
        public PlacePTGenMode TemplatePlacePTGenMode = PlacePTGenMode.Custom;

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static TemplatePlace FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<TemplatePlace>(json);
        }

        public static TemplatePlace FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<TemplatePlace>(data);
        }
    }
    /// <summary>
    /// 模板放置点唯一标识ID
    /// </summary>
    [Serializable]
    public struct TemplatePlacePointId : IDBValueConvert, IGriffinsCode, IComparable<TemplatePlacePointId>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 TemplatePlacePointId 实例
        /// </summary>
        /// <param name="id">字符串标识</param>
        public TemplatePlacePointId(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 空/未知放置点ID
        /// </summary>
        public readonly static TemplatePlacePointId Unknown = new TemplatePlacePointId(string.Empty);

        /// <summary>
        /// 返回字符串形式ID
        /// </summary>
        public override string ToString()
        {
            return id;
        }

        /// <summary>
        /// 字符串转为TemplatePlacePointId
        /// </summary>
        public static TemplatePlacePointId Parse(string val)
        {
            return new TemplatePlacePointId(val);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is TemplatePlacePointId))
                return false;
            return this == (TemplatePlacePointId)obj;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public static bool operator ==(TemplatePlacePointId a, TemplatePlacePointId b)
        {
            if (((object)a != null) && ((object)b != null))
                return string.Compare(a.id, b.id, true) == 0;
            else if (((object)a == null) && ((object)b == null))
                return true;
            return false;
        }

        public static bool operator !=(TemplatePlacePointId a, TemplatePlacePointId b)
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

        #region IComparable<TemplatePlacePointId>
        int IComparable<TemplatePlacePointId>.CompareTo(TemplatePlacePointId other)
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
}
