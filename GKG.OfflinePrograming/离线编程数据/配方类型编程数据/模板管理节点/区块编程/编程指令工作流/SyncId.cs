using GF_Gereric;
using Griffins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    /// <summary>
    /// 同步标记ID
    /// </summary>
    public class SyncItem
    {
        /// <summary>
        /// 同步ID
        /// </summary>
        public SyncID SyncId { get; set; }
        /// <summary>
        /// 同步ID级别
        /// </summary>
        public string SyncType; //系统级/工作流级
    }
    /// <summary>
    /// 同步id列表
    /// </summary>
    public class SyncIDList : List<SyncItem>
    {

    }
    /// <summary>
    /// 同步ID
    /// </summary>
    [Serializable]
    public struct SyncID : IDBValueConvert, IGriffinsCode, IComparable<SyncID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 SyncID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public SyncID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static SyncID Unknown = new SyncID(string.Empty);

        /// <summary>
        /// 返回 SyncID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>SyncID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为SyncID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的SyncID</returns>
        public static SyncID Parse(string val)
        {
            return new SyncID(val);
        }
        /// <summary>
        /// 确定指定的SyncID是否等于当前的SyncID
        /// </summary>
        /// <param name="obj">与当前的SyncID比较的SyncID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is SyncID))
                return false;
            return (this == (SyncID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 SyncID 的哈希代码</returns>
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
        public static bool operator ==(SyncID a, SyncID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个SyncID是否不等。
        /// </summary>
        /// <param name="a">要比较的SyncID a</param>
        /// <param name="b">要比较的SyncID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(SyncID a, SyncID b)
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

        #region IComparable<SyncID> 成员

        int IComparable<SyncID>.CompareTo(SyncID other)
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
