using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionFactoryConfigEditorViewModel : VisionConfigEditorViewModel
    {
        /// <summary>
        /// 初始化出厂配置编辑器视图模型。
        /// </summary>
        public VisionFactoryConfigEditorViewModel()
            : base("FactoryConfig")
        {
        }

        /// <summary>
        /// 创建出厂参数编辑器。
        /// </summary>
        /// <returns>出厂参数编辑器实例。</returns>
        protected override IVisionDriverParameterEditor CreateParameterEditor()
        {
            return new VisionFactoryParameterEditor();
        }
    }
}
