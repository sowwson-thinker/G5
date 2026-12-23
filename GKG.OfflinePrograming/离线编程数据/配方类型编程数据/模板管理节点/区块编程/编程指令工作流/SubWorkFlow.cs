using GF_Gereric;
using Griffins;

namespace GKG
{
    /// <summary>
    /// 子工作流
    /// </summary>
    public class SubWorkFlow
    {
        /// <summary>
        /// 子工作流ID
        /// </summary>
        public SubWorkFlowFlowID SubWorkFlowFlowID { get; set; }
        /// <summary>
        /// 指令列表
        /// </summary>
        public ProgramCommandList CmdList { get; set; } = new ProgramCommandList();
        /// <summary>
        /// 指令连线
        /// </summary>
        public CommandLinkList Links { get; set; } = new CommandLinkList();
    }

    /// <summary>
    /// 子工作流ID
    /// </summary>
    [Serializable]
    public struct SubWorkFlowFlowID : IDBValueConvert, IGriffinsCode, IComparable<SubWorkFlowFlowID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 SubWorkFlowFlowID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public SubWorkFlowFlowID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static SubWorkFlowFlowID Unknown = new SubWorkFlowFlowID(string.Empty);

        /// <summary>
        /// 返回 SubWorkFlowFlowID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>SubWorkFlowFlowID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为SubWorkFlowFlowID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的SubWorkFlowFlowID</returns>
        public static SubWorkFlowFlowID Parse(string val)
        {
            return new SubWorkFlowFlowID(val);
        }
        /// <summary>
        /// 确定指定的SubWorkFlowFlowID是否等于当前的SubWorkFlowFlowID
        /// </summary>
        /// <param name="obj">与当前的SubWorkFlowFlowID比较的SubWorkFlowFlowID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is SubWorkFlowFlowID))
                return false;
            return (this == (SubWorkFlowFlowID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 SubWorkFlowFlowID 的哈希代码</returns>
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
        public static bool operator ==(SubWorkFlowFlowID a, SubWorkFlowFlowID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个SubWorkFlowFlowID是否不等。
        /// </summary>
        /// <param name="a">要比较的SubWorkFlowFlowID a</param>
        /// <param name="b">要比较的SubWorkFlowFlowID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(SubWorkFlowFlowID a, SubWorkFlowFlowID b)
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

        #region IComparable<SubWorkFlowFlowID> 成员

        int IComparable<SubWorkFlowFlowID>.CompareTo(SubWorkFlowFlowID other)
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
