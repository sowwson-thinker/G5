
using GF_Gereric;
using Griffins;
using Griffins.ImeIOT.Generic;

namespace GKG
{
    /// <summary>
    /// Mark点
    /// </summary>
    public class MarkPoint
    {
        /// <summary>
        /// MarkID
        /// </summary>
        public MarkID Id { get; set; }
        /// <summary>
        /// Mark名称
        /// </summary>
        public string Name { get; set; } = "";
        /// <summary>
        /// 位置信息
        /// </summary>
        public AxisConstantValues[] Position {  get; set; } = new AxisConstantValues[0];
        /// <summary>
        /// Mark 视觉参数
        /// </summary>
        public SearchMarkParams SearchMarkParam { get; set; } = new SearchMarkParams();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static MarkPoint FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<MarkPoint>(json);
        }

        public static MarkPoint FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<MarkPoint>(data);
        }
    }
    /// <summary>
    /// MarkID
    /// </summary>
    [Serializable]
    public struct MarkID : IDBValueConvert, IGriffinsCode, IComparable<MarkID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 MarkID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public MarkID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static MarkID Unknown = new MarkID(string.Empty);

        /// <summary>
        /// 返回 MarkID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>MarkID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为MarkID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的MarkID</returns>
        public static MarkID Parse(string val)
        {
            return new MarkID(val);
        }
        /// <summary>
        /// 确定指定的MarkID是否等于当前的MarkID
        /// </summary>
        /// <param name="obj">与当前的MarkID比较的MarkID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is MarkID))
                return false;
            return (this == (MarkID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 MarkID 的哈希代码</returns>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        /// <summary>
        /// 比较两个MotionControlCategoryID是否相等。
        /// </summary>
        /// <param name="a">要比较的MotionControlCategoryID a</param>
        /// <param name="b">要比较的MotionControlCategoryID b</param>
        /// <returns>true:相等，false: 不等</returns>
        public static bool operator ==(MarkID a, MarkID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个MarkID是否不等。
        /// </summary>
        /// <param name="a">要比较的MarkID a</param>
        /// <param name="b">要比较的MarkID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(MarkID a, MarkID b)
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

        #region IComparable<MarkID> 成员

        int IComparable<MarkID>.CompareTo(MarkID other)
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
