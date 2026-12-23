using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionInitializationConfigEditor : VisionConfigEditorBase, IVisionInitializationConfigEditor
    {
        /// <summary>
        /// 初始化初始化配置编辑器。
        /// </summary>
        public VisionInitializationConfigEditor()
            : base(new VisionInitializationConfigEditorViewModel())
        {
        }
    }
}
