using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GKG.UI;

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

        /// <summary>
        /// 初始化配方参数编辑器视图模型。
        /// </summary>
        public VisionRecipeParameterEditorViewModel()
            : base("配方配置参数编辑器")
        {
            TitleViewModel = new TextBlockViewModel { Text = Title };
            SubtitleViewModel = new TextBlockViewModel { Text = "配方参数配置（Mark 参数 + 2D 检测参数）" };
            MarkHeaderViewModel = new TextBlockViewModel { Text = "Mark 参数" };
            MarkCameraHeaderViewModel = new TextBlockViewModel { Text = "相机参数" };
            MarkLightHeaderViewModel = new TextBlockViewModel { Text = "光源参数" };
            MarkScriptHeaderViewModel = new TextBlockViewModel { Text = "Mark 脚本参数" };
            BlobMarkHeaderViewModel = new TextBlockViewModel { Text = "Blob Mark 脚本参数" };
            BlobHeaderViewModel = new TextBlockViewModel { Text = "2D 检测参数" };
            BlobCameraHeaderViewModel = new TextBlockViewModel { Text = "相机参数" };
            BlobLightHeaderViewModel = new TextBlockViewModel { Text = "光源参数" };
            BlobScriptHeaderViewModel = new TextBlockViewModel { Text = "2D 脚本参数" };
            PassHeaderViewModel = new TextBlockViewModel { Text = "检测通过条件" };

            MarkMatchingModeComboxViewModel = new ComboxViewModel { ItemsSource = MatchingModes };
            MarkAverageGrayModeComboxViewModel = new ComboxViewModel { ItemsSource = AverageGrayModes };
            BlobPolarityComboxViewModel = new ComboxViewModel { ItemsSource = Polarities };
            BlobPassTypeComboxViewModel = new ComboxViewModel { ItemsSource = PassTypes };

            MarkModelPathInputViewModel = new PathInputViewModel();
            MarkMmPerPixelNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 0.001m, DecimalPlaces = 4 };
            MarkExposureValueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100000, Increment = 10 };
            MarkExposureThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100000, Increment = 10 };
            MarkContrastValueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            MarkContrastThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            MarkLightRedNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkLightGreenNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkLightBlueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkLightDepthNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkScoreNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1, Increment = 0.01m, DecimalPlaces = 2 };
            MarkAngleNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 360, Increment = 1 };
            MarkSearchRadioNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100, Increment = 1 };
            MarkEdgeBWThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkEdgeLengthThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            MarkAverageGrayValueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkAverageGrayLimitRadioNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100, Increment = 1 };
            MarkBlobLowThresholdMinNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkBlobLowThresholdMaxNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkBlobHighThresholdMinNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkBlobHighThresholdMaxNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            MarkBlobDetectDiameterNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 0.1m, DecimalPlaces = 3 };
            MarkBlobNoiseFilterNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            MarkBlobTargetSewingNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            MarkBlobLimitRadioNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100, Increment = 1 };
            MarkBlobRoundnessNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1, Increment = 0.01m, DecimalPlaces = 2 };
            BlobModelPathInputViewModel = new PathInputViewModel();
            BlobExposureValueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100000, Increment = 10 };
            BlobExposureThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100000, Increment = 10 };
            BlobContrastValueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            BlobContrastThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            BlobLightRedNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            BlobLightGreenNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            BlobLightBlueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            BlobLightDepthNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            BlobLowThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            BlobHighThresholdNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 255, Increment = 1 };
            BlobRectangularityNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1, Increment = 0.01m, DecimalPlaces = 2 };
            BlobNoiseFilterValueNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 0.5m, DecimalPlaces = 2 };
            BlobTargetSewingValueNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 0.5m, DecimalPlaces = 2 };
            BlobAreaFilteringMinValueNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 1 };
            BlobAreaFilteringMaxValueNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 1 };
            BlobPassMinNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 1, DecimalPlaces = 2 };
            BlobPassMaxNumericViewModel = new NumericViewModel { Minimum = 0, Increment = 1, DecimalPlaces = 2 };
            MarkAverageGrayEnabledToggleSwitchViewModel = new ToggleSwitchViewModel();
            MarkBlobEnabledToggleSwitchViewModel = new ToggleSwitchViewModel();
            MarkBlobIsRectangleToggleSwitchViewModel = new ToggleSwitchViewModel();
            BlobOneDMeasurementEnabledToggleSwitchViewModel = new ToggleSwitchViewModel();
            BlobNoiseFilterEnabledToggleSwitchViewModel = new ToggleSwitchViewModel();
            BlobAreaFilteringEnabledToggleSwitchViewModel = new ToggleSwitchViewModel();
            BlobFillHolesEnabledToggleSwitchViewModel = new ToggleSwitchViewModel();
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

        #region 界面控件视图模型

        /// <summary>标题文本视图模型。</summary>
        public TextBlockViewModel TitleViewModel { get; }

        /// <summary>辅助提示文本视图模型。</summary>
        public TextBlockViewModel SubtitleViewModel { get; }

        /// <summary>Mark 参数区域标题。</summary>
        public TextBlockViewModel MarkHeaderViewModel { get; }

        /// <summary>Mark 相机参数区域标题。</summary>
        public TextBlockViewModel MarkCameraHeaderViewModel { get; }

        /// <summary>Mark 光源参数区域标题。</summary>
        public TextBlockViewModel MarkLightHeaderViewModel { get; }

        /// <summary>Mark 脚本参数区域标题。</summary>
        public TextBlockViewModel MarkScriptHeaderViewModel { get; }

        /// <summary>Blob Mark 脚本参数区域标题。</summary>
        public TextBlockViewModel BlobMarkHeaderViewModel { get; }

        /// <summary>2D 检测参数区域标题。</summary>
        public TextBlockViewModel BlobHeaderViewModel { get; }

        /// <summary>2D 相机参数区域标题。</summary>
        public TextBlockViewModel BlobCameraHeaderViewModel { get; }

        /// <summary>2D 光源参数区域标题。</summary>
        public TextBlockViewModel BlobLightHeaderViewModel { get; }

        /// <summary>2D 脚本参数区域标题。</summary>
        public TextBlockViewModel BlobScriptHeaderViewModel { get; }

        /// <summary>检测通过条件区域标题。</summary>
        public TextBlockViewModel PassHeaderViewModel { get; }

        /// <summary>Mark 匹配模式下拉框视图模型。</summary>
        public ComboxViewModel MarkMatchingModeComboxViewModel { get; }

        /// <summary>平均灰度取值方式下拉框视图模型。</summary>
        public ComboxViewModel MarkAverageGrayModeComboxViewModel { get; }

        /// <summary>2D 极性下拉框视图模型。</summary>
        public ComboxViewModel BlobPolarityComboxViewModel { get; }

        /// <summary>2D 检测通过条件下拉框视图模型。</summary>
        public ComboxViewModel BlobPassTypeComboxViewModel { get; }

        /// <summary>Mark 模板路径文本控件视图模型。</summary>
        public PathInputViewModel MarkModelPathInputViewModel { get; }

        /// <summary>每像素毫米数数值控件视图模型。</summary>
        public NumericViewModel MarkMmPerPixelNumericViewModel { get; }

        /// <summary>Mark 曝光值数值控件视图模型。</summary>
        public NumericViewModel MarkExposureValueNumericViewModel { get; }

        /// <summary>Mark 曝光阈值数值控件视图模型。</summary>
        public NumericViewModel MarkExposureThresholdNumericViewModel { get; }

        /// <summary>Mark 对比度值数值控件视图模型。</summary>
        public NumericViewModel MarkContrastValueNumericViewModel { get; }

        /// <summary>Mark 对比度阈值数值控件视图模型。</summary>
        public NumericViewModel MarkContrastThresholdNumericViewModel { get; }

        /// <summary>Mark 红光数值控件视图模型。</summary>
        public NumericViewModel MarkLightRedNumericViewModel { get; }

        /// <summary>Mark 绿光数值控件视图模型。</summary>
        public NumericViewModel MarkLightGreenNumericViewModel { get; }

        /// <summary>Mark 蓝光数值控件视图模型。</summary>
        public NumericViewModel MarkLightBlueNumericViewModel { get; }

        /// <summary>Mark 光源深度数值控件视图模型。</summary>
        public NumericViewModel MarkLightDepthNumericViewModel { get; }

        /// <summary>Mark 通过分数数值控件视图模型。</summary>
        public NumericViewModel MarkScoreNumericViewModel { get; }

        /// <summary>Mark 角度范围数值控件视图模型。</summary>
        public NumericViewModel MarkAngleNumericViewModel { get; }

        /// <summary>Mark 查找比例数值控件视图模型。</summary>
        public NumericViewModel MarkSearchRadioNumericViewModel { get; }

        /// <summary>Mark 边缘黑白阈值数值控件视图模型。</summary>
        public NumericViewModel MarkEdgeBWThresholdNumericViewModel { get; }

        /// <summary>Mark 边缘长度阈值数值控件视图模型。</summary>
        public NumericViewModel MarkEdgeLengthThresholdNumericViewModel { get; }

        /// <summary>Mark 平均灰度标准值数值控件视图模型。</summary>
        public NumericViewModel MarkAverageGrayValueNumericViewModel { get; }

        /// <summary>Mark 灰度上下限比例数值控件视图模型。</summary>
        public NumericViewModel MarkAverageGrayLimitRadioNumericViewModel { get; }

        /// <summary>Mark Blob 低阈值最小值数值控件视图模型。</summary>
        public NumericViewModel MarkBlobLowThresholdMinNumericViewModel { get; }

        /// <summary>Mark Blob 低阈值最大值数值控件视图模型。</summary>
        public NumericViewModel MarkBlobLowThresholdMaxNumericViewModel { get; }

        /// <summary>Mark Blob 高阈值最小值数值控件视图模型。</summary>
        public NumericViewModel MarkBlobHighThresholdMinNumericViewModel { get; }

        /// <summary>Mark Blob 高阈值最大值数值控件视图模型。</summary>
        public NumericViewModel MarkBlobHighThresholdMaxNumericViewModel { get; }

        /// <summary>Mark Blob 检测直径数值控件视图模型。</summary>
        public NumericViewModel MarkBlobDetectDiameterNumericViewModel { get; }

        /// <summary>Mark Blob 杂质过滤数值控件视图模型。</summary>
        public NumericViewModel MarkBlobNoiseFilterNumericViewModel { get; }

        /// <summary>Mark Blob 目标缝合数值控件视图模型。</summary>
        public NumericViewModel MarkBlobTargetSewingNumericViewModel { get; }

        /// <summary>Mark Blob 上下限比例数值控件视图模型。</summary>
        public NumericViewModel MarkBlobLimitRadioNumericViewModel { get; }

        /// <summary>Mark Blob 圆度数值控件视图模型。</summary>
        public NumericViewModel MarkBlobRoundnessNumericViewModel { get; }

        /// <summary>2D 模板路径文本控件视图模型。</summary>
        public PathInputViewModel BlobModelPathInputViewModel { get; }

        /// <summary>2D 曝光值数值控件视图模型。</summary>
        public NumericViewModel BlobExposureValueNumericViewModel { get; }

        /// <summary>2D 曝光阈值数值控件视图模型。</summary>
        public NumericViewModel BlobExposureThresholdNumericViewModel { get; }

        /// <summary>2D 对比度值数值控件视图模型。</summary>
        public NumericViewModel BlobContrastValueNumericViewModel { get; }

        /// <summary>2D 对比度阈值数值控件视图模型。</summary>
        public NumericViewModel BlobContrastThresholdNumericViewModel { get; }

        /// <summary>2D 红光数值控件视图模型。</summary>
        public NumericViewModel BlobLightRedNumericViewModel { get; }

        /// <summary>2D 绿光数值控件视图模型。</summary>
        public NumericViewModel BlobLightGreenNumericViewModel { get; }

        /// <summary>2D 蓝光数值控件视图模型。</summary>
        public NumericViewModel BlobLightBlueNumericViewModel { get; }

        /// <summary>2D 光源深度数值控件视图模型。</summary>
        public NumericViewModel BlobLightDepthNumericViewModel { get; }

        /// <summary>2D 低阈值数值控件视图模型。</summary>
        public NumericViewModel BlobLowThresholdNumericViewModel { get; }

        /// <summary>2D 高阈值数值控件视图模型。</summary>
        public NumericViewModel BlobHighThresholdNumericViewModel { get; }

        /// <summary>2D 矩形度数值控件视图模型。</summary>
        public NumericViewModel BlobRectangularityNumericViewModel { get; }

        /// <summary>2D 杂质过滤值数值控件视图模型。</summary>
        public NumericViewModel BlobNoiseFilterValueNumericViewModel { get; }

        /// <summary>2D 目标缝合值数值控件视图模型。</summary>
        public NumericViewModel BlobTargetSewingValueNumericViewModel { get; }

        /// <summary>2D 最小面积数值控件视图模型。</summary>
        public NumericViewModel BlobAreaFilteringMinValueNumericViewModel { get; }

        /// <summary>2D 最大面积数值控件视图模型。</summary>
        public NumericViewModel BlobAreaFilteringMaxValueNumericViewModel { get; }

        /// <summary>2D 检测条件下限数值控件视图模型。</summary>
        public NumericViewModel BlobPassMinNumericViewModel { get; }

        /// <summary>2D 检测条件上限数值控件视图模型。</summary>
        public NumericViewModel BlobPassMaxNumericViewModel { get; }
        /// <summary>MarkAverageGrayEnabled 开关控件视图模型。</summary>
        public ToggleSwitchViewModel MarkAverageGrayEnabledToggleSwitchViewModel { get; }

        /// <summary>MarkBlobEnabled 开关控件视图模型。</summary>
        public ToggleSwitchViewModel MarkBlobEnabledToggleSwitchViewModel { get; }

        /// <summary>MarkBlobIsRectangle 开关控件视图模型。</summary>
        public ToggleSwitchViewModel MarkBlobIsRectangleToggleSwitchViewModel { get; }

        /// <summary>BlobOneDMeasurementEnabled 开关控件视图模型。</summary>
        public ToggleSwitchViewModel BlobOneDMeasurementEnabledToggleSwitchViewModel { get; }

        /// <summary>BlobNoiseFilterEnabled 开关控件视图模型。</summary>
        public ToggleSwitchViewModel BlobNoiseFilterEnabledToggleSwitchViewModel { get; }

        /// <summary>BlobAreaFilteringEnabled 开关控件视图模型。</summary>
        public ToggleSwitchViewModel BlobAreaFilteringEnabledToggleSwitchViewModel { get; }

        /// <summary>BlobFillHolesEnabled 开关控件视图模型。</summary>
        public ToggleSwitchViewModel BlobFillHolesEnabledToggleSwitchViewModel { get; }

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

        #endregion

        #region 数据读写

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public override void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            GVisionRecipeConfigParams config = VisionJson.FromBytes<GVisionRecipeConfigParams>(data);
            LoadMarkParams(config.MarkParams ?? new SearchMarkParams());
            LoadBlobParams(config.BlobParams ?? new SearchBlobParams());
            MarkMatchingModeComboxViewModel.SelectedItem = MatchingModes[ClampIndex(MarkMatchingModeIndex, MatchingModes.Count - 1)];
            MarkAverageGrayModeComboxViewModel.SelectedItem = AverageGrayModes[ClampIndex(MarkAverageGrayModeIndex, AverageGrayModes.Count - 1)];
            BlobPolarityComboxViewModel.SelectedItem = Polarities[ClampIndex(BlobPolarityIndex, Polarities.Count - 1)];
            BlobPassTypeComboxViewModel.SelectedItem = PassTypes[ClampIndex(BlobPassTypeIndex, PassTypes.Count - 1)];
            MarkModelPathInputViewModel.Text = MarkModelPath;
            MarkMmPerPixelNumericViewModel.Value = MarkMmPerPixel ?? 0;
            MarkExposureValueNumericViewModel.Value = MarkExposureValue ?? 0;
            MarkExposureThresholdNumericViewModel.Value = MarkExposureThreshold ?? 0;
            MarkContrastValueNumericViewModel.Value = MarkContrastValue ?? 0;
            MarkContrastThresholdNumericViewModel.Value = MarkContrastThreshold ?? 0;
            MarkLightRedNumericViewModel.Value = MarkLightRed ?? 0;
            MarkLightGreenNumericViewModel.Value = MarkLightGreen ?? 0;
            MarkLightBlueNumericViewModel.Value = MarkLightBlue ?? 0;
            MarkLightDepthNumericViewModel.Value = MarkLightDepth ?? 0;
            MarkScoreNumericViewModel.Value = MarkScore ?? 0;
            MarkAngleNumericViewModel.Value = MarkAngle ?? 0;
            MarkSearchRadioNumericViewModel.Value = MarkSearchRadio ?? 0;
            MarkEdgeBWThresholdNumericViewModel.Value = MarkEdgeBWThreshold ?? 0;
            MarkEdgeLengthThresholdNumericViewModel.Value = MarkEdgeLengthThreshold ?? 0;
            MarkAverageGrayValueNumericViewModel.Value = MarkAverageGrayValue ?? 0;
            MarkAverageGrayLimitRadioNumericViewModel.Value = MarkAverageGrayLimitRadio ?? 0;
            MarkBlobLowThresholdMinNumericViewModel.Value = MarkBlobLowThresholdMin ?? 0;
            MarkBlobLowThresholdMaxNumericViewModel.Value = MarkBlobLowThresholdMax ?? 0;
            MarkBlobHighThresholdMinNumericViewModel.Value = MarkBlobHighThresholdMin ?? 0;
            MarkBlobHighThresholdMaxNumericViewModel.Value = MarkBlobHighThresholdMax ?? 0;
            MarkBlobDetectDiameterNumericViewModel.Value = MarkBlobDetectDiameter ?? 0;
            MarkBlobNoiseFilterNumericViewModel.Value = MarkBlobNoiseFilter ?? 0;
            MarkBlobTargetSewingNumericViewModel.Value = MarkBlobTargetSewing ?? 0;
            MarkBlobLimitRadioNumericViewModel.Value = MarkBlobLimitRadio ?? 0;
            MarkBlobRoundnessNumericViewModel.Value = MarkBlobRoundness ?? 0;
            BlobModelPathInputViewModel.Text = BlobModelPath;
            BlobExposureValueNumericViewModel.Value = BlobExposureValue ?? 0;
            BlobExposureThresholdNumericViewModel.Value = BlobExposureThreshold ?? 0;
            BlobContrastValueNumericViewModel.Value = BlobContrastValue ?? 0;
            BlobContrastThresholdNumericViewModel.Value = BlobContrastThreshold ?? 0;
            BlobLightRedNumericViewModel.Value = BlobLightRed ?? 0;
            BlobLightGreenNumericViewModel.Value = BlobLightGreen ?? 0;
            BlobLightBlueNumericViewModel.Value = BlobLightBlue ?? 0;
            BlobLightDepthNumericViewModel.Value = BlobLightDepth ?? 0;
            BlobLowThresholdNumericViewModel.Value = BlobLowThreshold ?? 0;
            BlobHighThresholdNumericViewModel.Value = BlobHighThreshold ?? 0;
            BlobRectangularityNumericViewModel.Value = BlobRectangularity ?? 0;
            BlobNoiseFilterValueNumericViewModel.Value = BlobNoiseFilterValue ?? 0;
            BlobTargetSewingValueNumericViewModel.Value = BlobTargetSewingValue ?? 0;
            BlobAreaFilteringMinValueNumericViewModel.Value = BlobAreaFilteringMinValue ?? 0;
            BlobAreaFilteringMaxValueNumericViewModel.Value = BlobAreaFilteringMaxValue ?? 0;
            BlobPassMinNumericViewModel.Value = BlobPassMin ?? 0;
            BlobPassMaxNumericViewModel.Value = BlobPassMax ?? 0;
            MarkAverageGrayEnabledToggleSwitchViewModel.IsChecked = MarkAverageGrayEnabled;
            MarkBlobEnabledToggleSwitchViewModel.IsChecked = MarkBlobEnabled;
            MarkBlobIsRectangleToggleSwitchViewModel.IsChecked = MarkBlobIsRectangle;
            BlobOneDMeasurementEnabledToggleSwitchViewModel.IsChecked = BlobOneDMeasurementEnabled;
            BlobNoiseFilterEnabledToggleSwitchViewModel.IsChecked = BlobNoiseFilterEnabled;
            BlobAreaFilteringEnabledToggleSwitchViewModel.IsChecked = BlobAreaFilteringEnabled;
            BlobFillHolesEnabledToggleSwitchViewModel.IsChecked = BlobFillHolesEnabled;
        }

        /// <summary>
        /// 将当前输入应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            MarkMatchingModeIndex = IndexOf(MatchingModes, MarkMatchingModeComboxViewModel.SelectedItem as string);
            MarkAverageGrayModeIndex = IndexOf(AverageGrayModes, MarkAverageGrayModeComboxViewModel.SelectedItem as string);
            BlobPolarityIndex = IndexOf(Polarities, BlobPolarityComboxViewModel.SelectedItem as string);
            BlobPassTypeIndex = IndexOf(PassTypes, BlobPassTypeComboxViewModel.SelectedItem as string);
            MarkModelPath = MarkModelPathInputViewModel.Text;
            MarkMmPerPixel = MarkMmPerPixelNumericViewModel.Value;
            MarkExposureValue = MarkExposureValueNumericViewModel.Value;
            MarkExposureThreshold = MarkExposureThresholdNumericViewModel.Value;
            MarkContrastValue = MarkContrastValueNumericViewModel.Value;
            MarkContrastThreshold = MarkContrastThresholdNumericViewModel.Value;
            MarkLightRed = MarkLightRedNumericViewModel.Value;
            MarkLightGreen = MarkLightGreenNumericViewModel.Value;
            MarkLightBlue = MarkLightBlueNumericViewModel.Value;
            MarkLightDepth = MarkLightDepthNumericViewModel.Value;
            MarkScore = MarkScoreNumericViewModel.Value;
            MarkAngle = MarkAngleNumericViewModel.Value;
            MarkSearchRadio = MarkSearchRadioNumericViewModel.Value;
            MarkEdgeBWThreshold = MarkEdgeBWThresholdNumericViewModel.Value;
            MarkEdgeLengthThreshold = MarkEdgeLengthThresholdNumericViewModel.Value;
            MarkAverageGrayValue = MarkAverageGrayValueNumericViewModel.Value;
            MarkAverageGrayLimitRadio = MarkAverageGrayLimitRadioNumericViewModel.Value;
            MarkBlobLowThresholdMin = MarkBlobLowThresholdMinNumericViewModel.Value;
            MarkBlobLowThresholdMax = MarkBlobLowThresholdMaxNumericViewModel.Value;
            MarkBlobHighThresholdMin = MarkBlobHighThresholdMinNumericViewModel.Value;
            MarkBlobHighThresholdMax = MarkBlobHighThresholdMaxNumericViewModel.Value;
            MarkBlobDetectDiameter = MarkBlobDetectDiameterNumericViewModel.Value;
            MarkBlobNoiseFilter = MarkBlobNoiseFilterNumericViewModel.Value;
            MarkBlobTargetSewing = MarkBlobTargetSewingNumericViewModel.Value;
            MarkBlobLimitRadio = MarkBlobLimitRadioNumericViewModel.Value;
            MarkBlobRoundness = MarkBlobRoundnessNumericViewModel.Value;
            BlobModelPath = BlobModelPathInputViewModel.Text;
            BlobExposureValue = BlobExposureValueNumericViewModel.Value;
            BlobExposureThreshold = BlobExposureThresholdNumericViewModel.Value;
            BlobContrastValue = BlobContrastValueNumericViewModel.Value;
            BlobContrastThreshold = BlobContrastThresholdNumericViewModel.Value;
            BlobLightRed = BlobLightRedNumericViewModel.Value;
            BlobLightGreen = BlobLightGreenNumericViewModel.Value;
            BlobLightBlue = BlobLightBlueNumericViewModel.Value;
            BlobLightDepth = BlobLightDepthNumericViewModel.Value;
            BlobLowThreshold = BlobLowThresholdNumericViewModel.Value;
            BlobHighThreshold = BlobHighThresholdNumericViewModel.Value;
            BlobRectangularity = BlobRectangularityNumericViewModel.Value;
            BlobNoiseFilterValue = BlobNoiseFilterValueNumericViewModel.Value;
            BlobTargetSewingValue = BlobTargetSewingValueNumericViewModel.Value;
            BlobAreaFilteringMinValue = BlobAreaFilteringMinValueNumericViewModel.Value;
            BlobAreaFilteringMaxValue = BlobAreaFilteringMaxValueNumericViewModel.Value;
            BlobPassMin = BlobPassMinNumericViewModel.Value;
            BlobPassMax = BlobPassMaxNumericViewModel.Value;
            MarkAverageGrayEnabled = MarkAverageGrayEnabledToggleSwitchViewModel.IsChecked;
            MarkBlobEnabled = MarkBlobEnabledToggleSwitchViewModel.IsChecked;
            MarkBlobIsRectangle = MarkBlobIsRectangleToggleSwitchViewModel.IsChecked;
            BlobOneDMeasurementEnabled = BlobOneDMeasurementEnabledToggleSwitchViewModel.IsChecked;
            BlobNoiseFilterEnabled = BlobNoiseFilterEnabledToggleSwitchViewModel.IsChecked;
            BlobAreaFilteringEnabled = BlobAreaFilteringEnabledToggleSwitchViewModel.IsChecked;
            BlobFillHolesEnabled = BlobFillHolesEnabledToggleSwitchViewModel.IsChecked;

            var config = new GVisionRecipeConfigParams
            {
                MarkParams = BuildMarkParams(),
                BlobParams = BuildBlobParams()
            };
            _data = VisionJson.ToBytes(config);
            return true;
        }

        #endregion

        #region Mark 参数读写

        private void LoadMarkParams(SearchMarkParams mark)
        {
            MarkModelPath = mark.ModelPath ?? string.Empty;
            MarkMmPerPixel = ToDecimal(mark.mmPerPixel);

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

        private static int IndexOf(IReadOnlyList<string> options, string? value)
        {
            for (int i = 0; i < options.Count; i++)
            {
                if (options[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }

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
