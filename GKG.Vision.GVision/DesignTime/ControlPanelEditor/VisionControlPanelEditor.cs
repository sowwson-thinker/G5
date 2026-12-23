using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionControlPanelEditor : VisionConfigEditorBase, IVisionControlPanelEditor
    {
        /// <summary>
        /// 初始化控制面板配置编辑器。
        /// </summary>
        public VisionControlPanelEditor()
            : base(new VisionControlPanelEditorViewModel())
        {
        }
    }
}
