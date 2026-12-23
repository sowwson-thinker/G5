using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionControlPanelParameterEditor : VisionDriverParameterEditorBase<VisionControlPanelParameterEditorView>, IVisionDriverParameterEditor
    {
        /// <summary>
        /// 初始化控制面板参数编辑器。
        /// </summary>
        public VisionControlPanelParameterEditor()
            : base(new VisionControlPanelParameterEditorViewModel())
        {
        }
    }
}
