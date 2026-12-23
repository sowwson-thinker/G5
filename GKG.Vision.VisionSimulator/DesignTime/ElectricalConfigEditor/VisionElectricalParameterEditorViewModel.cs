using System.Collections.Generic;
using GKG.UI;

namespace GKG.Vision
{
    internal sealed class VisionElectricalParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private GVisionElectricalConfigParams _params = new GVisionElectricalConfigParams();

        /// <summary>
        /// 初始化电气参数编辑器视图模型。
        /// </summary>
        public VisionElectricalParameterEditorViewModel()
            : base("电气配置参数编辑器")
        {
            TitleViewModel = new TextBlockViewModel { Text = Title };
            SubtitleViewModel = new TextBlockViewModel { Text = "相机触发模式配置" };
            TriggerModeComboxViewModel = new ComboxViewModel { ItemsSource = TriggerModes, SelectedItem = ToDisplay(_params.TriggerMode) };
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
        /// 触发模式下拉框视图模型。
        /// </summary>
        public ComboxViewModel TriggerModeComboxViewModel { get; }

        /// <summary>
        /// 可选触发模式列表。
        /// </summary>
        public IReadOnlyList<string> TriggerModes { get; } = new[]
        {
            "Line0",
            "Line1",
            "SoftWare",
            "Source0"
        };

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public override void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            _params = VisionJson.FromBytes<GVisionElectricalConfigParams>(data);
            TriggerModeComboxViewModel.SelectedItem = ToDisplay(_params.TriggerMode);
        }

        /// <summary>
        /// 将当前选择应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            _params.TriggerMode = FromDisplay(TriggerModeComboxViewModel.SelectedItem as string);
            _data = VisionJson.ToBytes(_params);
            return true;
        }

        private static string ToDisplay(CameraTriggerMode mode)
        {
            return mode.ToString();
        }

        private static CameraTriggerMode FromDisplay(string value)
        {
            if (System.Enum.TryParse(value, out CameraTriggerMode mode))
            {
                return mode;
            }

            return CameraTriggerMode.SoftWare;
        }
    }
}
