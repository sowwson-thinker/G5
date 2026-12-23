using GF_Gereric;
using Griffins;

namespace GKG
{
    /// <summary>
    /// 器件类型模板（器件类型模板库中的一项）
    /// 对应 V2：离线编程数据 / 器件类型模板库 / 器件类型模板
    /// </summary>
    public class DeviceTypeTemplate
    {
        /// <summary>
        /// 器件类型ID
        /// </summary>
        public DeviceTypeID DeviceTypeId { get; set; }

        /// <summary>
        /// 器件类型名称
        /// </summary>
        public string DeviceTypeName { get; set; } = "";

        /// <summary>
        /// 配方类型器件模板信息列表
        /// 同一器件类型在不同配方类型下有不同的模板数据
        /// </summary>
        public RecipeTypeDeviceTemplateInfoList RecipeTypeDeviceTemplates { get; set; } = new RecipeTypeDeviceTemplateInfoList();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DeviceTypeTemplate FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DeviceTypeTemplate>(json);
        }

        public static DeviceTypeTemplate FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DeviceTypeTemplate>(data);
        }
    }

    /// <summary>
    /// 器件类型模板列表
    /// </summary>
    public class DeviceTypeTemplateList : List<DeviceTypeTemplate>
    {
        /// <summary>
        /// 按器件类型ID查找器件类型模板
        /// </summary>
        /// <param name="deviceTypeId">器件类型ID</param>
        /// <returns>找到的器件类型模板，未找到返回 null</returns>
        public DeviceTypeTemplate Find(DeviceTypeID deviceTypeId)
        {
            return this.Find((x) => { return x.DeviceTypeId == deviceTypeId; });
        }
    }

    /// <summary>
    /// 配方类型器件模板信息
    /// </summary>
    public class RecipeTypeDeviceTemplateInfo
    {
        /// <summary>
        /// 配方类型ID
        /// </summary>
        public RecipeTypeID RecipeTypeId { get; set; }

        /// <summary>
        /// 器件模板数据
        /// </summary>
        public byte[] DeviceTemplateData { get; set; } = new byte[0];
    }

    /// <summary>
    /// 配方类型器件模板信息列表
    /// </summary>
    public class RecipeTypeDeviceTemplateInfoList : List<RecipeTypeDeviceTemplateInfo>
    {
    }

    /// <summary>
    /// 器件类型ID
    /// </summary>
    [Serializable]
    public struct DeviceTypeID : IDBValueConvert, IGriffinsCode, IComparable<DeviceTypeID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 DeviceTypeID 实例
        /// </summary>
        /// <param name="id">字符串标识</param>
        public DeviceTypeID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 空/未知器件类型ID
        /// </summary>
        public readonly static DeviceTypeID Unknown = new DeviceTypeID(string.Empty);

        /// <summary>
        /// 返回字符串形式ID
        /// </summary>
        public override string ToString()
        {
            return id;
        }

        /// <summary>
        /// 字符串转为DeviceTypeID
        /// </summary>
        public static DeviceTypeID Parse(string val)
        {
            return new DeviceTypeID(val);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is DeviceTypeID))
                return false;
            return this == (DeviceTypeID)obj;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public static bool operator ==(DeviceTypeID a, DeviceTypeID b)
        {
            if (((object)a != null) && ((object)b != null))
                return string.Compare(a.id, b.id, true) == 0;
            else if (((object)a == null) && ((object)b == null))
                return true;
            return false;
        }

        public static bool operator !=(DeviceTypeID a, DeviceTypeID b)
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

        #region IComparable<DeviceTypeID>
        int IComparable<DeviceTypeID>.CompareTo(DeviceTypeID other)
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
