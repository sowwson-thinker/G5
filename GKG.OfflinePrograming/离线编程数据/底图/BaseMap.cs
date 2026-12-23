using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 地图类型
    /// </summary>
    public enum BaseMapType
    {
        /// <summary>
        /// Gerber 类型
        /// </summary>
        Gerber,
        /// <summary>
        /// DXF类型
        /// </summary>
        DXF,
        /// <summary>
        /// Txt类型
        /// </summary>
        Txt,
        /// <summary>
        /// 图片类型
        /// </summary>
        Picture,
    }
    public class BaseMap
    {
        /// <summary>
        /// 底图类型
        /// </summary>
        public BaseMapType MapType { get; set; }
        /// <summary>
        /// 底图数据
        /// </summary>
        public byte[] BaseMapData { get; set; } = new byte[0];

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static BaseMap FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<BaseMap>(json);
        }

        public static BaseMap FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<BaseMap>(data);
        }
    }
}
