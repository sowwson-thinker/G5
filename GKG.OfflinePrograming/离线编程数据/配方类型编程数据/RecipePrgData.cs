using GF_Gereric;

namespace GKG
{
    /// <summary>
    /// 配方类型编程数据
    /// 对应 V3：离线编程数据 / 配方类型编程数据列表 / 配方类型编程数据
    /// V3 相对 V2 的调整：本节点只保留「编程指令工作流列表」与「方案」两大块——
    ///   · 配置信息、缺省配方参数 下移到【方案】（Schemes.ConfigInfo / Schemes.DefaultRecipeParams）
    ///   · 轨迹属性值 下移到「编程指令工作流」（ProgramCmdWorkFlows[i].TrajAttrValues），
    ///     即轨迹属性随所属模板的工作流一起管理
    /// </summary>
    public class RecipePrgData
    {
        /// <summary>
        /// 配方类型ID
        /// </summary>
        public RecipeTypeID RecipeTypeId { get; set; }

        /// <summary>
        /// 【编程指令工作流列表】
        /// </summary>
        public ProgramCmdWorkFlowItemList ProgramCmdWorkFlows { get; set; } = new ProgramCmdWorkFlowItemList();

        /// <summary>
        /// 【方案】
        /// 含：配置信息、缺省配方参数、逻辑相机组 / 功能头组、轨迹·区域·指令三类配置方案
        /// </summary>
        public RecipeSchemeSet Schemes { get; set; } = new RecipeSchemeSet();

        /// <summary>
        /// 编辑信息
        /// 界面自身的元数据（视图状态等），由程序读写，不需要在界面上配置
        /// </summary>
        public byte[] EditInfo { get; set; } = new byte[0];

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static RecipePrgData FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<RecipePrgData>(json);
        }

        public static RecipePrgData FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<RecipePrgData>(data);
        }
    }

    /// <summary>
    /// 配方类型编程数据列表（按配方类型ID 区分）
    /// </summary>
    public class RecipePrgDataList : List<RecipePrgData>
    {
        /// <summary>
        /// 按配方类型ID取配方类型编程数据
        /// </summary>
        /// <param name="recipeTypeId">配方类型ID</param>
        /// <returns>找到的配方类型编程数据，未找到返回 null</returns>
        public RecipePrgData Find(RecipeTypeID recipeTypeId)
        {
            return this.Find((x) => { return x.RecipeTypeId == recipeTypeId; });
        }
    }
}
