using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionInitializationConfigEditorViewModel : VisionConfigEditorViewModel
    {
        /// <summary>
        /// 初始化初始化配置编辑器视图模型。
        /// </summary>
        public VisionInitializationConfigEditorViewModel()
            : base("InitializationConfig")
        {
        }

        /// <summary>
        /// 创建初始化参数编辑器。
        /// </summary>
        /// <returns>初始化参数编辑器实例。</returns>
        protected override IVisionDriverParameterEditor CreateParameterEditor()
        {
            return new VisionInitializationParameterEditor();
        }
    }
}
