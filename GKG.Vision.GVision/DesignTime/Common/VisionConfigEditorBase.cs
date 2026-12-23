using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal abstract class VisionConfigEditorBase : IVisionConfigEditor
    {
        private readonly VisionConfigEditorViewModel _viewModel;

        /// <summary>
        /// 初始化配置编辑器基类。
        /// </summary>
        /// <param name="viewModel">配置编辑器视图模型。</param>
        protected VisionConfigEditorBase(VisionConfigEditorViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        /// <summary>
        /// 根据控件标识获取参数编辑器。
        /// </summary>
        /// <param name="ControlID">控件标识。</param>
        /// <returns>参数编辑器实例。</returns>
        IVisionDriverParameterEditor IVisionConfigEditor.GetControlByID(string ControlID)
        {
            return _viewModel.GetControlByID(ControlID);
        }
    }
}
