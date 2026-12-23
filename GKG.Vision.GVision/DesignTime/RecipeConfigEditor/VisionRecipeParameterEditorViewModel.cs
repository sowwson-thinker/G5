using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GKG.Vision
{
    /// <summary>
    /// 配方参数编辑器视图模型。
    /// 包含两个配置区域：
    /// 1. Mark 参数 —— 对应 <see cref="SearchMarkParams"/>；
    /// 2. 2D 检测参数 —— 对应 <see cref="SearchBlobParams"/>。
    /// </summary>
    internal sealed class VisionRecipeParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private readonly Dictionary<string, string> _strings = new Dictionary<string, string>();
        private readonly Dictionary<string, decimal?> _decimals = new Dictionary<string, decimal?>();
        private readonly Dictionary<string, bool> _bools = new Dictionary<string, bool>();
        private readonly Dictionary<string, int> _ints = new Dictionary<string, int>();
        private GVisionRecipeConfigParams _workingConfig = new GVisionRecipeConfigParams();

        public string CalibrationId { get => GetString(nameof(CalibrationId)); set => SetString(nameof(CalibrationId), value); }

        /// <summary>
        /// 初始化配方参数编辑器视图模型。
        /// </summary>
        public VisionRecipeParameterEditorViewModel()
            : base("配方配置参数编辑器")
        {
        }

        #region 可选列表

        /// <summary>
        /// Mark 匹配模式选项。
        /// </summary>
        public IReadOnlyList<string> MatchingModes { get; } = new[] { "形状匹配", "灰度匹配" };

        /// <summary>
        /// 平均灰度取值方式选项。
        /// </summary>
        public IReadOnlyList<string> AverageGrayModes { get; } = new[] { "模板框", "搜索框", "自定义" };

        /// <summary>
        /// 2D 极性选项。
        /// </summary>
        public IReadOnlyList<string> Polarities { get; } = new[] { "白底黑点", "黑底白点" };

        /// <summary>
        /// 2D 检测通过条件选项。
        /// </summary>
        public IReadOnlyList<string> PassTypes { get; } = new[]
        {
            "总面积检测",
            "胶点个数检测",
            "最大胶点面积检测",
            "胶点直径偏移检测",
            "禁用检测",
            "漏点胶检测"
        };

        #endregion

        #region Mark 参数（SearchMarkParams）

        /// <summary>模板路径</summary>
        public string MarkModelPath { get => GetString(nameof(MarkModelPath)); set => SetString(nameof(MarkModelPath), value); }

        /// <summary>每像素毫米数</summary>
        public decimal? MarkMmPerPixel { get => GetDecimal(nameof(MarkMmPerPixel)); set => SetDecimal(nameof(MarkMmPerPixel), value); }

        /// <summary>曝光阈值</summary>
        public decimal? MarkExposureThreshold { get => GetDecimal(nameof(MarkExposureThreshold)); set => SetDecimal(nameof(MarkExposureThreshold), value); }

        /// <summary>曝光值</summary>
        public decimal? MarkExposureValue { get => GetDecimal(nameof(MarkExposureValue)); set => SetDecimal(nameof(MarkExposureValue), value); }

        /// <summary>对比度阈值</summary>
        public decimal? MarkContrastThreshold { get => GetDecimal(nameof(MarkContrastThreshold)); set => SetDecimal(nameof(MarkContrastThreshold), value); }

        /// <summary>对比度值</summary>
        public decimal? MarkContrastValue { get => GetDecimal(nameof(MarkContrastValue)); set => SetDecimal(nameof(MarkContrastValue), value); }

        /// <summary>红光</summary>
        public decimal? MarkLightRed { get => GetDecimal(nameof(MarkLightRed)); set => SetDecimal(nameof(MarkLightRed), value); }

        /// <summary>绿光</summary>
        public decimal? MarkLightGreen { get => GetDecimal(nameof(MarkLightGreen)); set => SetDecimal(nameof(MarkLightGreen), value); }

        /// <summary>蓝光</summary>
        public decimal? MarkLightBlue { get => GetDecimal(nameof(MarkLightBlue)); set => SetDecimal(nameof(MarkLightBlue), value); }

        /// <summary>光源深度</summary>
        public decimal? MarkLightDepth { get => GetDecimal(nameof(MarkLightDepth)); set => SetDecimal(nameof(MarkLightDepth), value); }

        /// <summary>Mark 通过分数</summary>
        public decimal? MarkScore { get => GetDecimal(nameof(MarkScore)); set => SetDecimal(nameof(MarkScore), value); }

        /// <summary>角度范围</summary>
        public decimal? MarkAngle { get => GetDecimal(nameof(MarkAngle)); set => SetDecimal(nameof(MarkAngle), value); }

        /// <summary>查找比例(%)</summary>
        public decimal? MarkSearchRadio { get => GetDecimal(nameof(MarkSearchRadio)); set => SetDecimal(nameof(MarkSearchRadio), value); }

        /// <summary>匹配模式（0 形状匹配 / 1 灰度匹配）</summary>
        public int MarkMatchingModeIndex { get => GetInt(nameof(MarkMatchingModeIndex)); set => SetInt(nameof(MarkMatchingModeIndex), value); }

        /// <summary>边缘黑白阈值</summary>
        public decimal? MarkEdgeBWThreshold { get => GetDecimal(nameof(MarkEdgeBWThreshold)); set => SetDecimal(nameof(MarkEdgeBWThreshold), value); }

        /// <summary>边缘长度阈值</summary>
        public decimal? MarkEdgeLengthThreshold { get => GetDecimal(nameof(MarkEdgeLengthThreshold)); set => SetDecimal(nameof(MarkEdgeLengthThreshold), value); }

        /// <summary>启用平均灰度值筛选</summary>
        public bool MarkAverageGrayEnabled { get => GetBool(nameof(MarkAverageGrayEnabled)); set => SetBool(nameof(MarkAverageGrayEnabled), value); }

        /// <summary>平均灰度取值方式（0 模板框 / 1 搜索框 / 2 自定义）</summary>
        public int MarkAverageGrayModeIndex { get => GetInt(nameof(MarkAverageGrayModeIndex)); set => SetInt(nameof(MarkAverageGrayModeIndex), value); }

        /// <summary>平均灰度标准值</summary>
        public decimal? MarkAverageGrayValue { get => GetDecimal(nameof(MarkAverageGrayValue)); set => SetDecimal(nameof(MarkAverageGrayValue), value); }

        /// <summary>平均灰度上下限比例</summary>
        public decimal? MarkAverageGrayLimitRadio { get => GetDecimal(nameof(MarkAverageGrayLimitRadio)); set => SetDecimal(nameof(MarkAverageGrayLimitRadio), value); }

        /// <summary>是否开启 Blob 定位</summary>
        public bool MarkBlobEnabled { get => GetBool(nameof(MarkBlobEnabled)); set => SetBool(nameof(MarkBlobEnabled), value); }

        /// <summary>是否矩形 Mark</summary>
        public bool MarkBlobIsRectangle { get => GetBool(nameof(MarkBlobIsRectangle)); set => SetBool(nameof(MarkBlobIsRectangle), value); }

        /// <summary>低阈值最小值</summary>
        public decimal? MarkBlobLowThresholdMin { get => GetDecimal(nameof(MarkBlobLowThresholdMin)); set => SetDecimal(nameof(MarkBlobLowThresholdMin), value); }

        /// <summary>低阈值最大值</summary>
        public decimal? MarkBlobLowThresholdMax { get => GetDecimal(nameof(MarkBlobLowThresholdMax)); set => SetDecimal(nameof(MarkBlobLowThresholdMax), value); }

        /// <summary>高阈值最小值</summary>
        public decimal? MarkBlobHighThresholdMin { get => GetDecimal(nameof(MarkBlobHighThresholdMin)); set => SetDecimal(nameof(MarkBlobHighThresholdMin), value); }

        /// <summary>高阈值最大值</summary>
        public decimal? MarkBlobHighThresholdMax { get => GetDecimal(nameof(MarkBlobHighThresholdMax)); set => SetDecimal(nameof(MarkBlobHighThresholdMax), value); }

        /// <summary>检测直径(mm)</summary>
        public decimal? MarkBlobDetectDiameter { get => GetDecimal(nameof(MarkBlobDetectDiameter)); set => SetDecimal(nameof(MarkBlobDetectDiameter), value); }

        /// <summary>杂质过滤</summary>
        public decimal? MarkBlobNoiseFilter { get => GetDecimal(nameof(MarkBlobNoiseFilter)); set => SetDecimal(nameof(MarkBlobNoiseFilter), value); }

        /// <summary>目标缝合</summary>
        public decimal? MarkBlobTargetSewing { get => GetDecimal(nameof(MarkBlobTargetSewing)); set => SetDecimal(nameof(MarkBlobTargetSewing), value); }

        /// <summary>上下限比例(%)</summary>
        public decimal? MarkBlobLimitRadio { get => GetDecimal(nameof(MarkBlobLimitRadio)); set => SetDecimal(nameof(MarkBlobLimitRadio), value); }

        /// <summary>圆度(0.0-1.0)</summary>
        public decimal? MarkBlobRoundness { get => GetDecimal(nameof(MarkBlobRoundness)); set => SetDecimal(nameof(MarkBlobRoundness), value); }

        #endregion

        #region 2D 检测参数（SearchBlobParams）

        /// <summary>模板路径</summary>
        public string BlobModelPath { get => GetString(nameof(BlobModelPath)); set => SetString(nameof(BlobModelPath), value); }

        /// <summary>曝光阈值</summary>
        public decimal? BlobExposureThreshold { get => GetDecimal(nameof(BlobExposureThreshold)); set => SetDecimal(nameof(BlobExposureThreshold), value); }

        /// <summary>曝光值</summary>
        public decimal? BlobExposureValue { get => GetDecimal(nameof(BlobExposureValue)); set => SetDecimal(nameof(BlobExposureValue), value); }

        /// <summary>对比度阈值</summary>
        public decimal? BlobContrastThreshold { get => GetDecimal(nameof(BlobContrastThreshold)); set => SetDecimal(nameof(BlobContrastThreshold), value); }

        /// <summary>对比度值</summary>
        public decimal? BlobContrastValue { get => GetDecimal(nameof(BlobContrastValue)); set => SetDecimal(nameof(BlobContrastValue), value); }

        /// <summary>红光</summary>
        public decimal? BlobLightRed { get => GetDecimal(nameof(BlobLightRed)); set => SetDecimal(nameof(BlobLightRed), value); }

        /// <summary>绿光</summary>
        public decimal? BlobLightGreen { get => GetDecimal(nameof(BlobLightGreen)); set => SetDecimal(nameof(BlobLightGreen), value); }

        /// <summary>蓝光</summary>
        public decimal? BlobLightBlue { get => GetDecimal(nameof(BlobLightBlue)); set => SetDecimal(nameof(BlobLightBlue), value); }

        /// <summary>光源深度</summary>
        public decimal? BlobLightDepth { get => GetDecimal(nameof(BlobLightDepth)); set => SetDecimal(nameof(BlobLightDepth), value); }

        /// <summary>低阈值</summary>
        public decimal? BlobLowThreshold { get => GetDecimal(nameof(BlobLowThreshold)); set => SetDecimal(nameof(BlobLowThreshold), value); }

        /// <summary>高阈值</summary>
        public decimal? BlobHighThreshold { get => GetDecimal(nameof(BlobHighThreshold)); set => SetDecimal(nameof(BlobHighThreshold), value); }

        /// <summary>矩形度(0.0-1.0)</summary>
        public decimal? BlobRectangularity { get => GetDecimal(nameof(BlobRectangularity)); set => SetDecimal(nameof(BlobRectangularity), value); }

        /// <summary>一维测量开关</summary>
        public bool BlobOneDMeasurementEnabled { get => GetBool(nameof(BlobOneDMeasurementEnabled)); set => SetBool(nameof(BlobOneDMeasurementEnabled), value); }

        /// <summary>杂质处理开关</summary>
        public bool BlobNoiseFilterEnabled { get => GetBool(nameof(BlobNoiseFilterEnabled)); set => SetBool(nameof(BlobNoiseFilterEnabled), value); }

        /// <summary>杂质过滤值</summary>
        public decimal? BlobNoiseFilterValue { get => GetDecimal(nameof(BlobNoiseFilterValue)); set => SetDecimal(nameof(BlobNoiseFilterValue), value); }

        /// <summary>目标缝合值</summary>
        public decimal? BlobTargetSewingValue { get => GetDecimal(nameof(BlobTargetSewingValue)); set => SetDecimal(nameof(BlobTargetSewingValue), value); }

        /// <summary>面积筛选开关</summary>
        public bool BlobAreaFilteringEnabled { get => GetBool(nameof(BlobAreaFilteringEnabled)); set => SetBool(nameof(BlobAreaFilteringEnabled), value); }

        /// <summary>最小面积</summary>
        public decimal? BlobAreaFilteringMinValue { get => GetDecimal(nameof(BlobAreaFilteringMinValue)); set => SetDecimal(nameof(BlobAreaFilteringMinValue), value); }

        /// <summary>最大面积</summary>
        public decimal? BlobAreaFilteringMaxValue { get => GetDecimal(nameof(BlobAreaFilteringMaxValue)); set => SetDecimal(nameof(BlobAreaFilteringMaxValue), value); }

        /// <summary>填充孔洞开关</summary>
        public bool BlobFillHolesEnabled { get => GetBool(nameof(BlobFillHolesEnabled)); set => SetBool(nameof(BlobFillHolesEnabled), value); }

        /// <summary>极性（0 白底黑点 / 1 黑底白点）</summary>
        public int BlobPolarityIndex { get => GetInt(nameof(BlobPolarityIndex)); set => SetInt(nameof(BlobPolarityIndex), value); }

        /// <summary>检测通过条件类型（对应 <see cref="DetectionPassType"/> 枚举值）</summary>
        public int BlobPassTypeIndex { get => GetInt(nameof(BlobPassTypeIndex)); set => SetInt(nameof(BlobPassTypeIndex), value); }

        /// <summary>检测通过条件下限</summary>
        public decimal? BlobPassMin { get => GetDecimal(nameof(BlobPassMin)); set => SetDecimal(nameof(BlobPassMin), value); }

        /// <summary>检测通过条件上限</summary>
        public decimal? BlobPassMax { get => GetDecimal(nameof(BlobPassMax)); set => SetDecimal(nameof(BlobPassMax), value); }

        public decimal? BlobMaxMissingArea { get => GetDecimal(nameof(BlobMaxMissingArea)); set => SetDecimal(nameof(BlobMaxMissingArea), value); }
        public decimal? BlobMaxBreakCount { get => GetDecimal(nameof(BlobMaxBreakCount)); set => SetDecimal(nameof(BlobMaxBreakCount), value); }
        public decimal? BlobMaxBreakLength { get => GetDecimal(nameof(BlobMaxBreakLength)); set => SetDecimal(nameof(BlobMaxBreakLength), value); }

        #endregion

        #region 运行参数

        public string MarkLightProfileAlias { get => GetString(nameof(MarkLightProfileAlias)); set => SetString(nameof(MarkLightProfileAlias), value); }
        public string BlobLightProfileAlias { get => GetString(nameof(BlobLightProfileAlias)); set => SetString(nameof(BlobLightProfileAlias), value); }

        #endregion

        #region 数据读写

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public override void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            _workingConfig = VisionJson.FromBytes<GVisionRecipeConfigParams>(data);
            CalibrationId = _workingConfig.CalibrationId;
            LoadMarkParams(_workingConfig.MarkParams ?? new SearchMarkParams());
            LoadBlobParams(_workingConfig.BlobParams ?? new SearchBlobParams());
        }

        /// <summary>
        /// 将当前输入应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            SearchMarkParams mark = BuildMarkParams();
            SearchBlobParams blob = BuildBlobParams();
            PreserveHiddenMarkFields(_workingConfig.MarkParams, mark);
            PreserveHiddenBlobFields(_workingConfig.BlobParams, blob);
            _workingConfig.CalibrationId = CalibrationId?.Trim() ?? string.Empty;
            _workingConfig.MarkParams = mark;
            _workingConfig.BlobParams = blob;
            if (string.IsNullOrWhiteSpace(_workingConfig.CalibrationId))
            {
                return false;
            }
            _data = VisionJson.ToBytes(_workingConfig);
            return true;
        }

        public IReadOnlyList<ROIBase> GetBlobRois()
        {
            return _workingConfig.BlobParams?.ScriptParameters?.ExpectedGlueROIList?.ToList() ?? new List<ROIBase>();
        }

        public void SetBlobRois(IEnumerable<ROIBase> rois)
        {
            _workingConfig.BlobParams ??= new SearchBlobParams();
            _workingConfig.BlobParams.ScriptParameters ??= new TwoDScriptParameters();
            _workingConfig.BlobParams.ScriptParameters.ExpectedGlueROIList = rois?.ToList() ?? new List<ROIBase>();
        }

        private static void PreserveHiddenMarkFields(SearchMarkParams? source, SearchMarkParams target)
        {
            if (source == null) return;
            target.RequestId = source.RequestId;
            target.SessionId = source.SessionId;
            target.TimeoutMs = source.TimeoutMs;
            target.CameraParameters.Gain = source.CameraParameters?.Gain ?? target.CameraParameters.Gain;
            target.ScriptParameters.ROISearchRegion = source.ScriptParameters?.ROISearchRegion;
            target.ScriptParameters.ROIModelRegions = source.ScriptParameters?.ROIModelRegions;
        }

        private static void PreserveHiddenBlobFields(SearchBlobParams? source, SearchBlobParams target)
        {
            if (source == null) return;
            target.RequestId = source.RequestId;
            target.SessionId = source.SessionId;
            target.TimeoutMs = source.TimeoutMs;
            target.CameraParameters.Gain = source.CameraParameters?.Gain ?? target.CameraParameters.Gain;
            target.ScriptParameters.ROIList = source.ScriptParameters?.ROIList ?? new List<ROIBase>();
            target.ScriptParameters.ExpectedGlueROIList = source.ScriptParameters?.ExpectedGlueROIList ?? new List<ROIBase>();
            if (source.ScriptParameters?.DetectionPass?.PassType == target.ScriptParameters.DetectionPass.PassType)
                target.ScriptParameters.DetectionPass.ConditionType = source.ScriptParameters.DetectionPass.ConditionType;
            if (source.ScriptParameters?.DetectionPass is GlueSpotDetectionPass sourceGlue
                && target.ScriptParameters.DetectionPass is GlueSpotDetectionPass targetGlue)
            {
                targetGlue.ConditionType = sourceGlue.ConditionType;
                targetGlue.MaxOffsetXNeg = sourceGlue.MaxOffsetXNeg;
                targetGlue.MaxOffsetXPos = sourceGlue.MaxOffsetXPos;
                targetGlue.MaxOffsetYNeg = sourceGlue.MaxOffsetYNeg;
                targetGlue.MaxOffsetYPos = sourceGlue.MaxOffsetYPos;
            }
        }

        #endregion

        #region Mark 参数读写

        private void LoadMarkParams(SearchMarkParams mark)
        {
            MarkModelPath = mark.ModelPath ?? string.Empty;
            MarkMmPerPixel = ToDecimal(mark.mmPerPixel);
            MarkLightProfileAlias = mark.LightParameters?.LightProfileAlias ?? string.Empty;

            CameraParameters camera = mark.CameraParameters ?? new CameraParameters();
            MarkExposureThreshold = camera.ExposureThreshold;
            MarkExposureValue = camera.ExposureValue;
            MarkContrastThreshold = camera.ContrastThreshold;
            MarkContrastValue = camera.ContrastValue;

            LightParameters light = mark.LightParameters ?? new LightParameters();
            MarkLightRed = light.Red;
            MarkLightGreen = light.Green;
            MarkLightBlue = light.Blue;
            MarkLightDepth = light.Depth;

            MarkScriptParameters script = mark.ScriptParameters ?? new MarkScriptParameters();
            MarkModelParameters model = script.MarkModelParameters ?? new MarkModelParameters();
            MarkScore = ToDecimal(model.Score);
            MarkAngle = ToDecimal(model.Angle);
            MarkSearchRadio = model.SearchRadio;
            MarkMatchingModeIndex = (int)model.MatchingMode;
            MarkEdgeBWThreshold = model.EdgeBWThreshold;
            MarkEdgeLengthThreshold = model.EdgeLengthThreshold;
            MarkAverageGrayEnabled = model.AverageGrayLevelFilteringEnabled;
            MarkAverageGrayModeIndex = (int)model.AverageGrayLevelMode;
            MarkAverageGrayValue = model.AverageGrayLevelValue;
            MarkAverageGrayLimitRadio = model.AverageGrayLevelLimitRadio;

            BlobMarkParameters blob = script.BlobMarkParameters ?? new BlobMarkParameters();
            MarkBlobEnabled = blob.Enabled;
            MarkBlobIsRectangle = blob.IsRectangleMark;
            MarkBlobLowThresholdMin = blob.LowThresholdMin;
            MarkBlobLowThresholdMax = blob.LowThresholdMax;
            MarkBlobHighThresholdMin = blob.HighThresholdMin;
            MarkBlobHighThresholdMax = blob.HighThresholdMax;
            MarkBlobDetectDiameter = ToDecimal(blob.DetectDiameter);
            MarkBlobNoiseFilter = blob.NoiseFilter;
            MarkBlobTargetSewing = blob.TargetSewing;
            MarkBlobLimitRadio = blob.LimitRadio;
            MarkBlobRoundness = ToDecimal(blob.Roundness);
        }

        private SearchMarkParams BuildMarkParams()
        {
            var mark = new SearchMarkParams
            {
                ModelPath = MarkModelPath ?? string.Empty,
                mmPerPixel = ToDouble(MarkMmPerPixel),
                CameraParameters = new CameraParameters
                {
                    ExposureThreshold = ToInt(MarkExposureThreshold),
                    ExposureValue = ToInt(MarkExposureValue),
                    ContrastThreshold = ToInt(MarkContrastThreshold),
                    ContrastValue = ToInt(MarkContrastValue)
                },
                LightParameters = new LightParameters
                {
                    LightProfileAlias = MarkLightProfileAlias?.Trim() ?? string.Empty,
                    Red = ToInt(MarkLightRed),
                    Green = ToInt(MarkLightGreen),
                    Blue = ToInt(MarkLightBlue),
                    Depth = ToInt(MarkLightDepth)
                },
                ScriptParameters = new MarkScriptParameters
                {
                    MarkModelParameters = new MarkModelParameters
                    {
                        Score = ToDouble(MarkScore),
                        Angle = ToDouble(MarkAngle),
                        SearchRadio = ToInt(MarkSearchRadio),
                        MatchingMode = (MatchingMode)ClampIndex(MarkMatchingModeIndex, 1),
                        EdgeBWThreshold = ToInt(MarkEdgeBWThreshold),
                        EdgeLengthThreshold = ToInt(MarkEdgeLengthThreshold),
                        AverageGrayLevelFilteringEnabled = MarkAverageGrayEnabled,
                        AverageGrayLevelMode = (GetAverageGrayLevelMode)ClampIndex(MarkAverageGrayModeIndex, 2),
                        AverageGrayLevelValue = ToInt(MarkAverageGrayValue),
                        AverageGrayLevelLimitRadio = ToInt(MarkAverageGrayLimitRadio)
                    },
                    BlobMarkParameters = new BlobMarkParameters
                    {
                        Enabled = MarkBlobEnabled,
                        IsRectangleMark = MarkBlobIsRectangle,
                        LowThresholdMin = ToInt(MarkBlobLowThresholdMin),
                        LowThresholdMax = ToInt(MarkBlobLowThresholdMax),
                        HighThresholdMin = ToInt(MarkBlobHighThresholdMin),
                        HighThresholdMax = ToInt(MarkBlobHighThresholdMax),
                        DetectDiameter = ToDouble(MarkBlobDetectDiameter),
                        NoiseFilter = ToInt(MarkBlobNoiseFilter),
                        TargetSewing = ToInt(MarkBlobTargetSewing),
                        LimitRadio = ToInt(MarkBlobLimitRadio),
                        Roundness = ToDouble(MarkBlobRoundness)
                    }
                }
            };
            return mark;
        }

        #endregion

        #region 2D 参数读写

        private void LoadBlobParams(SearchBlobParams blob)
        {
            BlobModelPath = blob.ModelPath ?? string.Empty;

            CameraParameters camera = blob.CameraParameters ?? new CameraParameters();
            BlobExposureThreshold = camera.ExposureThreshold;
            BlobExposureValue = camera.ExposureValue;
            BlobContrastThreshold = camera.ContrastThreshold;
            BlobContrastValue = camera.ContrastValue;

            LightParameters light = blob.LightParameters ?? new LightParameters();
            BlobLightProfileAlias = light.LightProfileAlias ?? string.Empty;
            BlobLightRed = light.Red;
            BlobLightGreen = light.Green;
            BlobLightBlue = light.Blue;
            BlobLightDepth = light.Depth;

            TwoDScriptParameters script = blob.ScriptParameters ?? new TwoDScriptParameters();
            BlobLowThreshold = script.LowThreshold;
            BlobHighThreshold = script.HighThreshold;
            BlobRectangularity = ToDecimal(script.Rectangularity);
            BlobOneDMeasurementEnabled = script.OneDMeasurementEnabled;
            BlobNoiseFilterEnabled = script.NoiseFilterEnabled;
            BlobNoiseFilterValue = ToDecimal(script.NoiseFilterValue);
            BlobTargetSewingValue = ToDecimal(script.TargetSewingValue);
            BlobAreaFilteringEnabled = script.AreaFilteringEnabled;
            BlobAreaFilteringMinValue = ToDecimal(script.AreaFilteringMinValue);
            BlobAreaFilteringMaxValue = ToDecimal(script.AreaFilteringMaxValue);
            BlobFillHolesEnabled = script.FillHolesEnabled;
            BlobPolarityIndex = (int)script.Polarity;
            BlobMaxMissingArea = ToDecimal(script.MaxMissingAreaPx2);
            BlobMaxBreakCount = script.MaxBreakCount;
            BlobMaxBreakLength = ToDecimal(script.MaxBreakLengthPx);

            DetectionPassBase pass = script.DetectionPass ?? new DisableDetectionPass();
            BlobPassTypeIndex = (int)pass.PassType;
            switch (pass)
            {
                case TotalAreaDetectionPass total:
                    BlobPassMin = ToDecimal(total.MinArea);
                    BlobPassMax = ToDecimal(total.MaxArea);
                    break;
                case GlueSpotCountDetectionPass count:
                    BlobPassMin = count.MinCount;
                    BlobPassMax = count.MaxCount;
                    break;
                case MaxGlueSpotAreaDetectionPass maxArea:
                    BlobPassMin = ToDecimal(maxArea.MinArea);
                    BlobPassMax = ToDecimal(maxArea.MaxArea);
                    break;
                case GlueSpotDetectionPass glueSpot:
                    BlobPassMin = ToDecimal(glueSpot.MinDiameter);
                    BlobPassMax = ToDecimal(glueSpot.MaxDiameter);
                    break;
                case MissingGlueSpotDetectionPass missing:
                    BlobPassMin = ToDecimal(missing.MinArea);
                    BlobPassMax = ToDecimal(missing.MaxArea);
                    break;
                default:
                    BlobPassMin = null;
                    BlobPassMax = null;
                    break;
            }
        }

        private SearchBlobParams BuildBlobParams()
        {
            var blob = new SearchBlobParams
            {
                ModelPath = BlobModelPath ?? string.Empty,
                CameraParameters = new CameraParameters
                {
                    ExposureThreshold = ToInt(BlobExposureThreshold),
                    ExposureValue = ToInt(BlobExposureValue),
                    ContrastThreshold = ToInt(BlobContrastThreshold),
                    ContrastValue = ToInt(BlobContrastValue)
                },
                LightParameters = new LightParameters
                {
                    LightProfileAlias = BlobLightProfileAlias?.Trim() ?? string.Empty,
                    Red = ToInt(BlobLightRed),
                    Green = ToInt(BlobLightGreen),
                    Blue = ToInt(BlobLightBlue),
                    Depth = ToInt(BlobLightDepth)
                },
                ScriptParameters = new TwoDScriptParameters
                {
                    LowThreshold = ToInt(BlobLowThreshold),
                    HighThreshold = ToInt(BlobHighThreshold),
                    Rectangularity = ToDouble(BlobRectangularity),
                    OneDMeasurementEnabled = BlobOneDMeasurementEnabled,
                    NoiseFilterEnabled = BlobNoiseFilterEnabled,
                    NoiseFilterValue = ToDouble(BlobNoiseFilterValue),
                    TargetSewingValue = ToDouble(BlobTargetSewingValue),
                    AreaFilteringEnabled = BlobAreaFilteringEnabled,
                    AreaFilteringMinValue = ToDouble(BlobAreaFilteringMinValue),
                    AreaFilteringMaxValue = ToDouble(BlobAreaFilteringMaxValue),
                    FillHolesEnabled = BlobFillHolesEnabled,
                    Polarity = (PolarityType)ClampIndex(BlobPolarityIndex, 1),
                    MaxMissingAreaPx2 = ToDouble(BlobMaxMissingArea),
                    MaxBreakCount = ToInt(BlobMaxBreakCount),
                    MaxBreakLengthPx = ToDouble(BlobMaxBreakLength),
                    DetectionPass = BuildDetectionPass(ClampIndex(BlobPassTypeIndex, 5))
                }
            };
            return blob;
        }

        private DetectionPassBase BuildDetectionPass(int passTypeIndex)
        {
            double min = ToDoubleSafe(BlobPassMin);
            double max = ToDoubleSafe(BlobPassMax);
            return (DetectionPassType)passTypeIndex switch
            {
                DetectionPassType.TotalAreaDetection => new TotalAreaDetectionPass { MinArea = min, MaxArea = max },
                DetectionPassType.GlueSpotCountDetection => new GlueSpotCountDetectionPass { MinCount = (int)min, MaxCount = (int)max },
                DetectionPassType.MaxGlueSpotAreaDetection => new MaxGlueSpotAreaDetectionPass { MinArea = min, MaxArea = max },
                DetectionPassType.GlueSpotDetection => new GlueSpotDetectionPass { MinDiameter = min, MaxDiameter = max },
                DetectionPassType.MissingGlueSpotDetection => new MissingGlueSpotDetectionPass { MinArea = min, MaxArea = max },
                _ => new DisableDetectionPass(),
            };
        }

        #endregion

        #region 属性存储辅助

        private string GetString(string key)
        {
            return _strings.TryGetValue(key, out string? value) ? value : string.Empty;
        }

        private void SetString(string key, string? value, [CallerMemberName] string? propertyName = null)
        {
            string newValue = value ?? string.Empty;
            if (_strings.TryGetValue(key, out string? old) && old == newValue)
            {
                return;
            }

            _strings[key] = newValue;
            OnPropertyChanged(propertyName);
        }

        private decimal? GetDecimal(string key)
        {
            return _decimals.TryGetValue(key, out decimal? value) ? value : null;
        }

        private void SetDecimal(string key, decimal? value, [CallerMemberName] string? propertyName = null)
        {
            if (_decimals.TryGetValue(key, out decimal? old) && old == value)
            {
                return;
            }

            _decimals[key] = value;
            OnPropertyChanged(propertyName);
        }

        private bool GetBool(string key)
        {
            return _bools.TryGetValue(key, out bool value) && value;
        }

        private void SetBool(string key, bool value, [CallerMemberName] string? propertyName = null)
        {
            if (_bools.TryGetValue(key, out bool old) && old == value)
            {
                return;
            }

            _bools[key] = value;
            OnPropertyChanged(propertyName);
        }

        private int GetInt(string key)
        {
            return _ints.TryGetValue(key, out int value) ? value : 0;
        }

        private void SetInt(string key, int value, [CallerMemberName] string? propertyName = null)
        {
            if (_ints.TryGetValue(key, out int old) && old == value)
            {
                return;
            }

            _ints[key] = value;
            OnPropertyChanged(propertyName);
        }

        #endregion

        #region 数值转换

        private static int ClampIndex(int value, int max)
        {
            return value < 0 ? 0 : (value > max ? max : value);
        }

        private static int ToInt(decimal? value)
        {
            return (int)(value ?? 0);
        }

        private static double ToDouble(decimal? value)
        {
            return (double)(value ?? 0);
        }

        private static decimal? ToDecimal(double value)
        {
            return (decimal?)value;
        }

        private static double ToDoubleSafe(decimal? value)
        {
            return value.HasValue ? (double)value.Value : 0;
        }

        #endregion
    }
}
