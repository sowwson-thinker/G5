using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal sealed class VisionFactoryConfigEditor : VisionConfigEditorBase, IVisionFactoryConfigEditor
    {
        /// <summary>
        /// 初始化出厂配置编辑器。
        /// </summary>
        public VisionFactoryConfigEditor()
            : base(new VisionFactoryConfigEditorViewModel())
        {
        }
    }
}
