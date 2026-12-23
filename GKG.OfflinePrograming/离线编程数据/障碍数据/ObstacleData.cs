using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 障碍数据
    /// </summary>
    public class ObstacleData
    {
        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static ObstacleData FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<ObstacleData>(json);
        }

        public static ObstacleData FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<ObstacleData>(data);
        }
    }
}
