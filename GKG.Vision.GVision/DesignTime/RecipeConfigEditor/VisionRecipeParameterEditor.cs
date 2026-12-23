using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionRecipeParameterEditor : VisionDriverParameterEditorBase<VisionRecipeParameterEditorView>, IVisionDriverParameterEditor
    {
        /// <summary>
        /// 初始化配方参数编辑器。
        /// </summary>
        public VisionRecipeParameterEditor()
            : base(new VisionRecipeParameterEditorViewModel())
        {
        }
    }
}
