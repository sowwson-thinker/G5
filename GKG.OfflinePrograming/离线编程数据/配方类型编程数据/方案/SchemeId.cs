using GF_Gereric;
using Griffins;

namespace GKG
{

    /// <summary>
    /// 配置方案唯一标识ID
    /// </summary>
    [Serializable]
    public struct SchemeId : IDBValueConvert, IGriffinsCode, IComparable<SchemeId>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 SchemeId 实例
        /// </summary>
        /// <param name="id">字符串标识</param>
        public SchemeId(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 空/未知方案ID
        /// </summary>
        public readonly static SchemeId Unknown = new SchemeId(string.Empty);

        /// <summary>
        /// 返回字符串形式ID
        /// </summary>
        public override string ToString()
        {
            return id;
        }

        /// <summary>
        /// 字符串转为SchemeId
        /// </summary>
        public static SchemeId Parse(string val)
        {
            return new SchemeId(val);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is SchemeId))
                return false;
            return this == (SchemeId)obj;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public static bool operator ==(SchemeId a, SchemeId b)
        {
            if (((object)a != null) && ((object)b != null))
                return string.Compare(a.id, b.id, true) == 0;
            else if (((object)a == null) && ((object)b == null))
                return true;
            return false;
        }

        public static bool operator !=(SchemeId a, SchemeId b)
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

        #region IComparable<SchemeId>
        int IComparable<SchemeId>.CompareTo(SchemeId other)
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
