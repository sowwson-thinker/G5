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
    /// 组ID
    /// </summary>
    [Serializable]
    public struct GroupID : IDBValueConvert, IGriffinsCode, IComparable<GroupID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 GroupID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public GroupID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static GroupID Unknown = new GroupID(string.Empty);

        /// <summary>
        /// 返回 GroupID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>GroupID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为GroupID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的GroupID</returns>
        public static GroupID Parse(string val)
        {
            return new GroupID(val);
        }
        /// <summary>
        /// 确定指定的GroupID是否等于当前的GroupID
        /// </summary>
        /// <param name="obj">与当前的GroupID比较的GroupID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is GroupID))
                return false;
            return (this == (GroupID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 GroupID 的哈希代码</returns>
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
        public static bool operator ==(GroupID a, GroupID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个GroupID是否不等。
        /// </summary>
        /// <param name="a">要比较的GroupID a</param>
        /// <param name="b">要比较的GroupID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(GroupID a, GroupID b)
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

        #region IComparable<GroupID> 成员

        int IComparable<GroupID>.CompareTo(GroupID other)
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
