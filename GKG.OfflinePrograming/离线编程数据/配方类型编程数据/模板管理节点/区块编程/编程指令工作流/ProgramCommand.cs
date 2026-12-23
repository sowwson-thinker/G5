
using GF_Gereric;
using Griffins;

namespace GKG
{
    /// <summary>
    /// 单条编程指令
    /// </summary>
    public class ProgramCommand
    {
        /// <summary>
        /// 编程指令ID
        /// </summary>
        public PrgCmdID CmdId { get; set; }
        /// <summary>
        /// 编程指令类型ID
        /// </summary>
        public PrgCmdTypeID CmdType { get; set; }
        /// <summary>
        /// 指令参数
        /// </summary>
        public byte[] CmdParamBin { get; set; }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static ProgramCommand FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<ProgramCommand>(json);
        }

        public static ProgramCommand FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<ProgramCommand>(data);
        }
    }
    /// <summary>
    /// 指令列表
    /// </summary>
    public class ProgramCommandList : List<ProgramCommand>
    {
        public ProgramCommand Find(PrgCmdID cmdId)
        {
            return this.Find((x) => { return cmdId == x.CmdId; });
        }
    }
    /// <summary>
    /// 编程指令ID
    /// </summary>
    [Serializable]
    public struct PrgCmdID : IDBValueConvert, IGriffinsCode, IComparable<PrgCmdID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 PrgCmdID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public PrgCmdID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static PrgCmdID Unknown = new PrgCmdID(string.Empty);

        /// <summary>
        /// 返回 PrgCmdID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>PrgCmdID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为PrgCmdID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的PrgCmdID</returns>
        public static PrgCmdID Parse(string val)
        {
            return new PrgCmdID(val);
        }
        /// <summary>
        /// 确定指定的PrgCmdID是否等于当前的PrgCmdID
        /// </summary>
        /// <param name="obj">与当前的PrgCmdID比较的PrgCmdID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is PrgCmdID))
                return false;
            return (this == (PrgCmdID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 PrgCmdID 的哈希代码</returns>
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
        public static bool operator ==(PrgCmdID a, PrgCmdID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个PrgCmdID是否不等。
        /// </summary>
        /// <param name="a">要比较的PrgCmdID a</param>
        /// <param name="b">要比较的PrgCmdID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(PrgCmdID a, PrgCmdID b)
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

        #region IComparable<PrgCmdID> 成员

        int IComparable<PrgCmdID>.CompareTo(PrgCmdID other)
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
    /// 编程指令类型ID
    /// </summary>
    [Serializable]
    public struct PrgCmdTypeID : IDBValueConvert, IGriffinsCode, IComparable<PrgCmdTypeID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 PrgCmdTypeID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public PrgCmdTypeID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static PrgCmdTypeID Unknown = new PrgCmdTypeID(string.Empty);

        /// <summary>
        /// 返回 PrgCmdTypeID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>PrgCmdTypeID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为PrgCmdTypeID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的PrgCmdTypeID</returns>
        public static PrgCmdTypeID Parse(string val)
        {
            return new PrgCmdTypeID(val);
        }
        /// <summary>
        /// 确定指定的PrgCmdTypeID是否等于当前的PrgCmdTypeID
        /// </summary>
        /// <param name="obj">与当前的PrgCmdTypeID比较的PrgCmdTypeID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is PrgCmdTypeID))
                return false;
            return (this == (PrgCmdTypeID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 PrgCmdTypeID 的哈希代码</returns>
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
        public static bool operator ==(PrgCmdTypeID a, PrgCmdTypeID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个PrgCmdTypeID是否不等。
        /// </summary>
        /// <param name="a">要比较的PrgCmdTypeID a</param>
        /// <param name="b">要比较的PrgCmdTypeID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(PrgCmdTypeID a, PrgCmdTypeID b)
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

        #region IComparable<PrgCmdTypeID> 成员

        int IComparable<PrgCmdTypeID>.CompareTo(PrgCmdTypeID other)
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
