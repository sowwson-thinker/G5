using System.Collections.Generic;

namespace GKG.Vision
{
    internal sealed class VisionFactoryParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private GVisionFactoryConfigParams _params = new GVisionFactoryConfigParams();
        private string _selectedResolution;
        private string _selectedColorMode;

        /// <summary>
        /// 初始化出厂参数编辑器视图模型。
        /// </summary>
        public VisionFactoryParameterEditorViewModel()
            : base("出厂配置参数编辑器")
        {
            _selectedResolution = ResolutionToDisplay(_params.Resolution);
            _selectedColorMode = _params.IsColor ? ColorColor : ColorMono;
        }

        private const string ColorColor = "彩色";
        private const string ColorMono = "黑白";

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
        /// 当前选中的相机分辨率。
        /// </summary>
        public string SelectedResolution
        {
            get => _selectedResolution;
            set
            {
                if (_selectedResolution == value)
                {
                    return;
                }

                _selectedResolution = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 当前选中的画面类型（黑白 / 彩色）。
        /// </summary>
        public string SelectedColorMode
        {
            get => _selectedColorMode;
            set
            {
                if (_selectedColorMode == value)
                {
                    return;
                }

                _selectedColorMode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public override void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            _params = VisionJson.FromBytes<GVisionFactoryConfigParams>(data);
            SelectedResolution = ResolutionToDisplay(_params.Resolution);
            SelectedColorMode = _params.IsColor ? ColorColor : ColorMono;
        }

        /// <summary>
        /// 将当前选择应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            _params.Resolution = ResolutionFromDisplay(SelectedResolution);
            _params.IsColor = SelectedColorMode == ColorColor;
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
