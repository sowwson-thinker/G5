using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionElectricalConfigEditor : VisionConfigEditorBase, IVisionElectricalConfigEditor
    {
        /// <summary>
        /// 初始化电气配置编辑器。
        /// </summary>
        public VisionElectricalConfigEditor()
            : base(new VisionElectricalConfigEditorViewModel())
        {
        }
    }
}
