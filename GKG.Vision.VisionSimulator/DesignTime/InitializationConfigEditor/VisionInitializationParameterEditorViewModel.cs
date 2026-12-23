using GKG.UI;

namespace GKG.Vision
{
    internal sealed class VisionInitializationParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private GVisionInitializationConfigParams _params = new GVisionInitializationConfigParams();

        /// <summary>
        /// 初始化初始化参数编辑器视图模型。
        /// </summary>
        public VisionInitializationParameterEditorViewModel()
            : base("初始化配置参数编辑器")
        {
            TitleViewModel = new TextBlockViewModel { Text = Title };
            SubtitleViewModel = new TextBlockViewModel { Text = "曝光参数配置" };
            ExposureValueNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 100000, Increment = 10 };
            ExposureGainNumericViewModel = new NumericViewModel { Minimum = 0, Maximum = 1000, Increment = 1 };
            FolderPathInputViewModel = new PathInputViewModel { SelectFolder = true };
        }

        /// <summary>
        /// 标题文本视图模型。
        /// </summary>
        public TextBlockViewModel TitleViewModel { get; }

        /// <summary>
        /// 辅助提示文本视图模型。
        /// </summary>
        public TextBlockViewModel SubtitleViewModel { get; }

        /// <summary>
        /// 曝光值数值控件视图模型。
        /// </summary>
        public NumericViewModel ExposureValueNumericViewModel { get; }

        /// <summary>
        /// 曝光增益数值控件视图模型。
        /// </summary>
        public NumericViewModel ExposureGainNumericViewModel { get; }

        /// <summary>
        /// 图像文件夹路径控件视图模型。
        /// </summary>
        public PathInputViewModel FolderPathInputViewModel { get; }

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public override void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            _params = VisionJson.FromBytes<GVisionInitializationConfigParams>(data);
            ExposureValueNumericViewModel.Value = _params.ExposureValue;
            ExposureGainNumericViewModel.Value = _params.ExposureGain;
            FolderPathInputViewModel.Text = _params.folderPath ?? string.Empty;
        }

        /// <summary>
        /// 将当前输入应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            _params.ExposureValue = (int)ExposureValueNumericViewModel.Value;
            _params.ExposureGain = (int)ExposureGainNumericViewModel.Value;
            _params.folderPath = FolderPathInputViewModel.Text;
            _data = VisionJson.ToBytes(_params);
            return true;
        }
    }
}
