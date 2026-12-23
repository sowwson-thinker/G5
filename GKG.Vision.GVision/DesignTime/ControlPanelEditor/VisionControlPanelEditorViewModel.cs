using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionControlPanelEditorViewModel : VisionConfigEditorViewModel
    {
        /// <summary>
        /// 初始化控制面板配置编辑器视图模型。
        /// </summary>
        public VisionControlPanelEditorViewModel()
            : base("ControlPanel")
        {
        }

        /// <summary>
        /// 创建控制面板参数编辑器。
        /// </summary>
        /// <returns>控制面板参数编辑器实例。</returns>
        protected override IVisionDriverParameterEditor CreateParameterEditor()
        {
            return new VisionControlPanelParameterEditor();
        }
    }
}
