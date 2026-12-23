using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 配方基本信息
    /// </summary>
    public class RecipeBaseInfo
    {
        /// <summary>
        /// 配方唯一ID
        /// </summary>
        public RecipeID RecipeId { get; set; }

        /// <summary>
        /// 配方名称
        /// </summary>
        public string RecipeName { get; set; } = "";

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; } = "";

        /// <summary>
        /// 配方描述信息
        /// </summary>
        public string Description { get; set; } = "";

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static RecipeBaseInfo FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<RecipeBaseInfo>(json);
        }

        public static RecipeBaseInfo FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<RecipeBaseInfo>(data);
        }
    }
}
