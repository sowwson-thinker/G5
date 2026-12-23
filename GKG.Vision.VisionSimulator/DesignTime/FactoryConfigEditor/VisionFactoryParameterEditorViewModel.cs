using System.Collections.Generic;
using GKG.UI;

namespace GKG.Vision
{
    internal sealed class VisionFactoryParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private GVisionFactoryConfigParams _params = new GVisionFactoryConfigParams();

        private const string ColorColor = "彩色";
        private const string ColorMono = "黑白";

        /// <summary>
        /// 初始化出厂参数编辑器视图模型。
        /// </summary>
        public VisionFactoryParameterEditorViewModel()
            : base("出厂配置参数编辑器")
        {
            TitleViewModel = new TextBlockViewModel { Text = Title };
            SubtitleViewModel = new TextBlockViewModel { Text = "相机分辨率与画面类型配置" };
            ResolutionComboxViewModel = new ComboxViewModel { ItemsSource = Resolutions, SelectedItem = ResolutionToDisplay(_params.Resolution) };
            ColorModeComboxViewModel = new ComboxViewModel { ItemsSource = ColorModes, SelectedItem = _params.IsColor ? ColorColor : ColorMono };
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
        /// 相机分辨率下拉框视图模型。
        /// </summary>
        public ComboxViewModel ResolutionComboxViewModel { get; }

        /// <summary>
        /// 画面类型下拉框视图模型。
        /// </summary>
        public ComboxViewModel ColorModeComboxViewModel { get; }

        /// <summary>
        /// 可选相机分辨率列表。
        /// </summary>
        public IReadOnlyList<string> Resolutions { get; } = new[]
        {
            "130W",
            "500W",
            "1200W"
        };

        /// <summary>
        /// 可选画面类型列表。
        /// </summary>
        public IReadOnlyList<string> ColorModes { get; } = new[]
        {
            ColorMono,
            ColorColor
        };

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public override void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            _params = VisionJson.FromBytes<GVisionFactoryConfigParams>(data);
            ResolutionComboxViewModel.SelectedItem = ResolutionToDisplay(_params.Resolution);
            ColorModeComboxViewModel.SelectedItem = _params.IsColor ? ColorColor : ColorMono;
        }

        /// <summary>
        /// 将当前选择应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            _params.Resolution = ResolutionFromDisplay(ResolutionComboxViewModel.SelectedItem as string);
            _params.IsColor = ColorModeComboxViewModel.SelectedItem as string == ColorColor;
            _data = VisionJson.ToBytes(_params);
            return true;
        }

        private static string ResolutionToDisplay(CameraResolution resolution)
        {
            return resolution switch
            {
                CameraResolution.R500W => "500W",
                CameraResolution.R1200W => "1200W",
                _ => "130W",
            };
        }

        private static CameraResolution ResolutionFromDisplay(string value)
        {
            return value switch
            {
                "500W" => CameraResolution.R500W,
                "1200W" => CameraResolution.R1200W,
                _ => CameraResolution.R130W,
            };
        }
    }
}
