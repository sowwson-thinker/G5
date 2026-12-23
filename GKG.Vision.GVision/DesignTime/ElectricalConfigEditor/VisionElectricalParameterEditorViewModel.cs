using System.Collections.Generic;

namespace GKG.Vision
{
    internal sealed class VisionElectricalParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private GVisionElectricalConfigParams _params = new GVisionElectricalConfigParams();
        private string _selectedTriggerMode;

        /// <summary>
        /// 初始化电气参数编辑器视图模型。
        /// </summary>
        public VisionElectricalParameterEditorViewModel()
            : base("电气配置参数编辑器")
        {
            _selectedTriggerMode = ToDisplay(_params.TriggerMode);
        }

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
        /// 当前选中的触发模式。
        /// </summary>
        public string SelectedTriggerMode
        {
            get => _selectedTriggerMode;
            set
            {
                if (_selectedTriggerMode == value)
                {
                    return;
                }

                _selectedTriggerMode = value;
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
            _params = VisionJson.FromBytes<GVisionElectricalConfigParams>(data);
            SelectedTriggerMode = ToDisplay(_params.TriggerMode);
        }

        /// <summary>
        /// 将当前选择应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            _params.TriggerMode = FromDisplay(SelectedTriggerMode);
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
