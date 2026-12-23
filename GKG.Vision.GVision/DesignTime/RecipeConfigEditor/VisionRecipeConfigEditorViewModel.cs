using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionRecipeConfigEditorViewModel : VisionConfigEditorViewModel
    {
        /// <summary>
        /// 初始化配方配置编辑器视图模型。
        /// </summary>
        public VisionRecipeConfigEditorViewModel()
            : base("RecipeConfig")
        {
        }

        /// <summary>
        /// 创建配方参数编辑器。
        /// </summary>
        /// <returns>配方参数编辑器实例。</returns>
        protected override IVisionDriverParameterEditor CreateParameterEditor()
        {
            return new VisionRecipeParameterEditor();
        }
    }
}
