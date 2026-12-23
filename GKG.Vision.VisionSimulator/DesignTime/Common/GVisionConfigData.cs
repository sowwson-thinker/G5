namespace GKG.Vision
{
    /// <summary>
    /// 相机触发模式。
    /// </summary>
    public enum CameraTriggerMode
    {
        /// <summary>
        /// Line0 触发
        /// </summary>
        Line0 = 0,

        /// <summary>
        /// Line1 触发
        /// </summary>
        Line1 = 1,

        /// <summary>
        /// 软件触发
        /// </summary>
        SoftWare = 2,

        /// <summary>
        /// Source0 触发
        /// </summary>
        Source0 = 3,
    }

    /// <summary>
    /// 电气配置参数（相机触发模式）。
    /// </summary>
    public class GVisionElectricalConfigParams
    {
        /// <summary>
        /// 相机触发模式
        /// </summary>
        public CameraTriggerMode TriggerMode { get; set; } = CameraTriggerMode.SoftWare;
    }

    /// <summary>
    /// 相机分辨率。
    /// </summary>
    public enum CameraResolution
    {
        /// <summary>
        /// 130 万像素
        /// </summary>
        R130W = 0,

        /// <summary>
        /// 500 万像素
        /// </summary>
        R500W = 1,

        /// <summary>
        /// 1200 万像素
        /// </summary>
        R1200W = 2,
    }

    /// <summary>
    /// 出厂配置参数（相机分辨率与画面类型）。
    /// </summary>
    public class GVisionFactoryConfigParams
    {
        /// <summary>
        /// 相机分辨率
        /// </summary>
        public CameraResolution Resolution { get; set; } = CameraResolution.R130W;

        /// <summary>
        /// 是否彩色画面（false 表示黑白画面）
        /// </summary>
        public bool IsColor { get; set; }
    }

    /// <summary>
    /// 初始化配置参数（曝光值 / 曝光增益 / 文件夹路径）。
    /// </summary>
    public class GVisionInitializationConfigParams
    {
        /// <summary>
        /// 曝光值
        /// </summary>
        public int ExposureValue { get; set; }

        /// <summary>
        /// 曝光增益
        /// </summary>
        public int ExposureGain { get; set; }

        /// <summary>
        /// 文件夹路径
        /// </summary>
        public string folderPath {  get; set; }
    }

    /// <summary>
    /// 控制面板参数（曝光值 / 曝光增益 / 对比度）。
    /// </summary>
    public class GVisionControlPanelParams
    {
        /// <summary>
        /// 曝光值
        /// </summary>
        public int ExposureValue { get; set; }

        /// <summary>
        /// 曝光增益
        /// </summary>
        public int ExposureGain { get; set; }

        /// <summary>
        /// 对比度值
        /// </summary>
        public int ContrastValue { get; set; }
    }

    /// <summary>
    /// 配方配置参数（Mark 参数 + 2D 检测参数）。
    /// </summary>
    public class GVisionRecipeConfigParams
    {
        /// <summary>
        /// Mark 参数（SearchMarkParams）
        /// </summary>
        public SearchMarkParams MarkParams { get; set; } = new SearchMarkParams();

        /// <summary>
        /// 2D 检测参数（SearchBlobParams）
        /// </summary>
        public SearchBlobParams BlobParams { get; set; } = new SearchBlobParams();
    }
}
