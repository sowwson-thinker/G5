namespace GKG
{
    /// <summary>
    /// 缺省配方参数
    /// 对应 V2：配方类型编程数据 / 【缺省配方参数】
    /// 参数按「整板级 → 模板级 → 轨迹级」「整板级 → 区域级」分级存放，
    /// 下级为空时向上回退使用上级参数。
    /// </summary>
    public class DefaultRecipeParams
    {
        /// <summary>
        /// 轨迹配方参数
        /// </summary>
        public TrajRecipeParamSet TrajRecipeParams { get; set; } = new TrajRecipeParamSet();

        /// <summary>
        /// 区域配方参数
        /// </summary>
        public AreaRecipeParamSet AreaRecipeParams { get; set; } = new AreaRecipeParamSet();

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static DefaultRecipeParams FromJson(string json)
        {
            return OfflinePrgJsonSerializer.FromJson<DefaultRecipeParams>(json);
        }

        public static DefaultRecipeParams FromJsonBytes(byte[] data)
        {
            return OfflinePrgJsonSerializer.FromJsonBytes<DefaultRecipeParams>(data);
        }
    }

    /// <summary>
    /// 轨迹配方参数（分级）
    /// </summary>
    public class TrajRecipeParamSet
    {
        /// <summary>
        /// 整板级轨迹配方参数
        /// 用于整板中的所有轨迹，可以为空
        /// </summary>
        public byte[] BoardTrajRecipeParam { get; set; } = new byte[0];

        /// <summary>
        /// 模板级轨迹配方参数列表
        /// 个性化的模板才需要定义，没有定义的使用整板级轨迹配方参数
        /// </summary>
        public TemplateLevelTrajRecipeParamList TemplateLevelParams { get; set; } = new TemplateLevelTrajRecipeParamList();

        /// <summary>
        /// 轨迹级轨迹配方参数列表
        /// 个性化的轨迹才需要定义，没有定义的使用模板级轨迹配方参数
        /// </summary>
        public TrajLevelTrajRecipeParamList TrajLevelParams { get; set; } = new TrajLevelTrajRecipeParamList();

        /// <summary>
        /// 按模板ID取模板级轨迹配方参数
        /// </summary>
        /// <param name="templateId">模板ID（包含模板ID和子区域下的子模板ID）</param>
        /// <returns>找到的模板级参数，未找到返回 null</returns>
        public TemplateLevelTrajRecipeParam FindTemplateLevel(TemplateID templateId)
        {
            return this.TemplateLevelParams.Find((x) => { return x.TemplateId == templateId; });
        }

        /// <summary>
        /// 按轨迹ID取轨迹级轨迹配方参数
        /// </summary>
        /// <param name="trajId">轨迹ID（包含模板和子区域下子模板的轨迹）</param>
        /// <returns>找到的轨迹级参数，未找到返回 null</returns>
        public TrajLevelTrajRecipeParam FindTrajLevel(TrajectoryID trajId)
        {
            return this.TrajLevelParams.Find((x) => { return x.TrajId == trajId; });
        }
    }

    /// <summary>
    /// 模板级轨迹配方参数
    /// </summary>
    public class TemplateLevelTrajRecipeParam
    {
        /// <summary>
        /// 模板ID（包含模板ID和子区域下的子模板ID）
        /// </summary>
        public TemplateID TemplateId { get; set; }

        /// <summary>
        /// 是否自定义模板（区域下的自定义模板）
        /// </summary>
        public bool IsCustomTemplate { get; set; }

        /// <summary>
        /// 所属区域ID
        /// 为自定义模板时有效
        /// </summary>
        public AreaId OwnerAreaId { get; set; }

        /// <summary>
        /// 模板级轨迹配方参数
        /// 用于区块中的所有轨迹，可以为空
        /// </summary>
        public byte[] TrajRecipeParam { get; set; } = new byte[0];
    }

    /// <summary>
    /// 模板级轨迹配方参数列表
    /// </summary>
    public class TemplateLevelTrajRecipeParamList : List<TemplateLevelTrajRecipeParam>
    {
        /// <summary>
        /// 按模板ID查找
        /// </summary>
        /// <param name="templateId">模板ID</param>
        /// <returns>找到的模板级参数，未找到返回 null</returns>
        public TemplateLevelTrajRecipeParam Find(TemplateID templateId)
        {
            return this.Find((x) => { return x.TemplateId == templateId; });
        }
    }

    /// <summary>
    /// 轨迹级轨迹配方参数
    /// </summary>
    public class TrajLevelTrajRecipeParam
    {
        /// <summary>
        /// 轨迹ID（包含模板和子区域下子模板的轨迹）
        /// </summary>
        public TrajectoryID TrajId { get; set; }

        /// <summary>
        /// 轨迹配方参数
        /// 用于单条轨迹，为空则使用模板级轨迹配方参数
        /// </summary>
        public byte[] TrajRecipeParam { get; set; } = new byte[0];
    }

    /// <summary>
    /// 轨迹级轨迹配方参数列表
    /// </summary>
    public class TrajLevelTrajRecipeParamList : List<TrajLevelTrajRecipeParam>
    {
        /// <summary>
        /// 按轨迹ID查找
        /// </summary>
        /// <param name="trajId">轨迹ID</param>
        /// <returns>找到的轨迹级参数，未找到返回 null</returns>
        public TrajLevelTrajRecipeParam Find(TrajectoryID trajId)
        {
            return this.Find((x) => { return x.TrajId == trajId; });
        }
    }

    /// <summary>
    /// 区域配方参数（分级）
    /// </summary>
    public class AreaRecipeParamSet
    {
        /// <summary>
        /// 整板级区域配方参数
        /// 用于整板中的所有区域，可以为空
        /// </summary>
        public byte[] BoardAreaRecipeParam { get; set; } = new byte[0];

        /// <summary>
        /// 区域级区域配方参数列表
        /// 个性化的区域才需要定义，没有定义的使用整板级区域配方参数
        /// </summary>
        public AreaLevelAreaRecipeParamList AreaLevelParams { get; set; } = new AreaLevelAreaRecipeParamList();

        /// <summary>
        /// 按区域ID取区域级区域配方参数
        /// </summary>
        /// <param name="areaId">区域ID（可以是区域ID和子区域ID）</param>
        /// <returns>找到的区域级参数，未找到返回 null</returns>
        public AreaLevelAreaRecipeParam FindAreaLevel(AreaId areaId)
        {
            return this.AreaLevelParams.Find(areaId);
        }
    }

    /// <summary>
    /// 区域级区域配方参数
    /// </summary>
    public class AreaLevelAreaRecipeParam
    {
        /// <summary>
        /// 区域ID（可以是区域ID和子区域ID）
        /// </summary>
        public AreaId AreaId { get; set; }

        /// <summary>
        /// 是否子区域
        /// </summary>
        public bool IsSubArea { get; set; }

        /// <summary>
        /// 所属模板ID
        /// 为子区域时有效
        /// </summary>
        public TemplateID OwnerTemplateId { get; set; }

        /// <summary>
        /// 区域配方参数
        /// 用于单个区域，为空则使用整板级区域配方参数
        /// </summary>
        public byte[] AreaRecipeParam { get; set; } = new byte[0];
    }

    /// <summary>
    /// 区域级区域配方参数列表
    /// </summary>
    public class AreaLevelAreaRecipeParamList : List<AreaLevelAreaRecipeParam>
    {
        /// <summary>
        /// 按区域ID查找
        /// </summary>
        /// <param name="areaId">区域ID</param>
        /// <returns>找到的区域级参数，未找到返回 null</returns>
        public AreaLevelAreaRecipeParam Find(AreaId areaId)
        {
            return this.Find((x) => { return x.AreaId == areaId; });
        }
    }
}
