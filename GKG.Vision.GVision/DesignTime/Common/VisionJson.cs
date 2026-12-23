namespace GKG.Vision
{
    /// <summary>
    /// 配置数据的 JSON 序列化辅助类。
    /// </summary>
    internal static class VisionJson
    {
        /// <summary>
        /// 将对象序列化为 JSON 字节数组。
        /// </summary>
        /// <param name="value">待序列化对象。</param>
        /// <returns>JSON 字节数组。</returns>
        public static byte[] ToBytes(object value)
        {
            try
            {
                return System.Text.Encoding.UTF8.GetBytes(VisionContractJson.Serialize(value));
            }
            catch
            {
                return Array.Empty<byte>();
            }
        }

        /// <summary>
        /// 从 JSON 字节数组反序列化对象；空数据或解析失败时返回默认实例。
        /// </summary>
        /// <typeparam name="T">目标类型。</typeparam>
        /// <param name="data">JSON 字节数组。</param>
        /// <returns>反序列化结果。</returns>
        public static T FromBytes<T>(byte[] data) where T : class, new()
        {
            if (data == null || data.Length == 0)
            {
                return new T();
            }

            try
            {
                string json = System.Text.Encoding.UTF8.GetString(data);
                return VisionContractJson.Deserialize<T>(json) ?? new T();
            }
            catch
            {
                return new T();
            }
        }
    }
}
