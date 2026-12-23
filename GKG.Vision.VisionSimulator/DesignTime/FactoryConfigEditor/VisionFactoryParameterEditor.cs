using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionFactoryParameterEditor : VisionDriverParameterEditorBase<VisionFactoryParameterEditorView>, IVisionDriverParameterEditor
    {
        /// <summary>
        /// 初始化出厂参数编辑器。
        /// </summary>
        public VisionFactoryParameterEditor()
            : base(new VisionFactoryParameterEditorViewModel())
        {
        }
    }
}
