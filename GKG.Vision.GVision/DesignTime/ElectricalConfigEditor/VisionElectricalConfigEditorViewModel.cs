using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionElectricalConfigEditorViewModel : VisionConfigEditorViewModel
    {
        /// <summary>
        /// 初始化电气配置编辑器视图模型。
        /// </summary>
        public VisionElectricalConfigEditorViewModel()
            : base("ElectricalConfig")
        {
        }

        /// <summary>
        /// 创建电气参数编辑器。
        /// </summary>
        /// <returns>电气参数编辑器实例。</returns>
        protected override IVisionDriverParameterEditor CreateParameterEditor()
        {
            return new VisionElectricalParameterEditor();
        }
    }
}
