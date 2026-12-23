using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionRecipeConfigEditor : VisionConfigEditorBase, IVisionRecipeConfigEditor
    {
        /// <summary>
        /// 初始化配方配置编辑器。
        /// </summary>
        public VisionRecipeConfigEditor()
            : base(new VisionRecipeConfigEditorViewModel())
        {
        }
    }
}
