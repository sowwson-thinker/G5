using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionElectricalParameterEditor : VisionDriverParameterEditorBase<VisionElectricalParameterEditorView>, IVisionDriverParameterEditor
    {
        /// <summary>
        /// 初始化电气参数编辑器。
        /// </summary>
        public VisionElectricalParameterEditor()
            : base(new VisionElectricalParameterEditorViewModel())
        {
        }
    }
}
