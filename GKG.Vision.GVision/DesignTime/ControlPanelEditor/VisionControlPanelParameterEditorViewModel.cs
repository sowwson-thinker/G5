namespace GKG.Vision
{
    internal sealed class VisionControlPanelParameterEditorViewModel : VisionDriverParameterEditorViewModelBase
    {
        private GVisionControlPanelParams _params = new GVisionControlPanelParams();
        private decimal? _exposureValue;
        private decimal? _exposureGain;
        private decimal? _contrastValue;

        /// <summary>
        /// 初始化控制面板参数编辑器视图模型。
        /// </summary>
        public VisionControlPanelParameterEditorViewModel()
            : base("控制面板参数编辑器")
        {
        }

        /// <summary>
        /// 曝光值。
        /// </summary>
        public decimal? ExposureValue
        {
            get => _exposureValue;
            set
            {
                if (_exposureValue == value)
                {
                    return;
                }

                _exposureValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 曝光增益。
        /// </summary>
        public decimal? ExposureGain
        {
            get => _exposureGain;
            set
            {
                if (_exposureGain == value)
                {
                    return;
                }

                _exposureGain = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 对比度值。
        /// </summary>
        public decimal? ContrastValue
        {
            get => _contrastValue;
            set
            {
                if (_contrastValue == value)
                {
                    return;
                }

                _contrastValue = value;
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
            _params = VisionJson.FromBytes<GVisionControlPanelParams>(data);
            ExposureValue = _params.ExposureValue;
            ExposureGain = _params.ExposureGain;
            ContrastValue = _params.ContrastValue;
        }

        /// <summary>
        /// 将当前输入应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public override bool TryApply()
        {
            _params.ExposureValue = (int)(ExposureValue ?? 0);
            _params.ExposureGain = (int)(ExposureGain ?? 0);
            _params.ContrastValue = (int)(ContrastValue ?? 0);
            _data = VisionJson.ToBytes(_params);
            return true;
        }
    }
}
