using GF_Gereric;
using Griffins;

namespace GKG
{
    /// <summary>
    /// 配方ID
    /// </summary>
    [Serializable]
    public struct RecipeID : IDBValueConvert, IGriffinsCode, IComparable<RecipeID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 RecipeID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public RecipeID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static RecipeID Unknown = new RecipeID(string.Empty);

        /// <summary>
        /// 返回 RecipeID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>RecipeID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为RecipeID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的RecipeID</returns>
        public static RecipeID Parse(string val)
        {
            return new RecipeID(val);
        }
        /// <summary>
        /// 确定指定的RecipeID是否等于当前的RecipeID
        /// </summary>
        /// <param name="obj">与当前的RecipeID比较的RecipeID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is RecipeID))
                return false;
            return (this == (RecipeID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 RecipeID 的哈希代码</returns>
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
        public static bool operator ==(RecipeID a, RecipeID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个RecipeID是否不等。
        /// </summary>
        /// <param name="a">要比较的RecipeID a</param>
        /// <param name="b">要比较的RecipeID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(RecipeID a, RecipeID b)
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

        #region IComparable<RecipeID> 成员

        int IComparable<RecipeID>.CompareTo(RecipeID other)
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
    /// <summary>
    /// 配方类型ID
    /// </summary>
    [Serializable]
    public struct RecipeTypeID : IDBValueConvert, IGriffinsCode, IComparable<RecipeTypeID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 RecipeTypeID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public RecipeTypeID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static RecipeTypeID Unknown = new RecipeTypeID(string.Empty);

        /// <summary>
        /// 返回 RecipeTypeID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>RecipeTypeID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为RecipeTypeID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的RecipeTypeID</returns>
        public static RecipeTypeID Parse(string val)
        {
            return new RecipeTypeID(val);
        }
        /// <summary>
        /// 确定指定的RecipeTypeID是否等于当前的RecipeTypeID
        /// </summary>
        /// <param name="obj">与当前的RecipeTypeID比较的RecipeTypeID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is RecipeTypeID))
                return false;
            return (this == (RecipeTypeID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 RecipeTypeID 的哈希代码</returns>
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
        public static bool operator ==(RecipeTypeID a, RecipeTypeID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个RecipeTypeID是否不等。
        /// </summary>
        /// <param name="a">要比较的RecipeTypeID a</param>
        /// <param name="b">要比较的RecipeTypeID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(RecipeTypeID a, RecipeTypeID b)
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

        #region IComparable<RecipeTypeID> 成员

        int IComparable<RecipeTypeID>.CompareTo(RecipeTypeID other)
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
