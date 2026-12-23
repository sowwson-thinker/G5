using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionInitializationParameterEditor : VisionDriverParameterEditorBase<VisionInitializationParameterEditorView>, IVisionDriverParameterEditor
    {
        /// <summary>
        /// 初始化初始化参数编辑器。
        /// </summary>
        public VisionInitializationParameterEditor()
            : base(new VisionInitializationParameterEditorViewModel())
        {
        }
    }
}
