using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    internal interface IVisionDriverParameterEditorView
    {
        event EventHandler? AfterModify;

        object ViewObject { get; }

        /// <summary>
        /// 设置当前视图绑定的视图模型。
        /// </summary>
        /// <param name="viewModel">参数编辑视图模型。</param>
        void SetViewModel(VisionDriverParameterEditorViewModelBase viewModel);

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        void SetData(byte[] data);

        /// <summary>
        /// 获取当前编辑后的配置数据。
        /// </summary>
        /// <returns>配置数据字节数组。</returns>
        byte[] GetData();
    }

    internal abstract class VisionDriverParameterEditorBase<TView> : IVisionDriverParameterEditor where TView : IVisionDriverParameterEditorView, new()
    {
        private readonly TView _view;
        private event EventHandler? _afterModify;

        /// <summary>
        /// 初始化参数编辑器并绑定对应的视图模型。
        /// </summary>
        /// <param name="viewModel">参数编辑视图模型。</param>
        protected VisionDriverParameterEditorBase(VisionDriverParameterEditorViewModelBase viewModel)
        {
            _view = new TView();
            _view.SetViewModel(viewModel);
            _view.AfterModify += (_, _) => _afterModify?.Invoke(this, EventArgs.Empty);
        }

        event EventHandler IVisionDriverParameterEditor.AfterModify
        {
            add => _afterModify += value;
            remove => _afterModify -= value;
        }

        object IVisionDriverParameterEditor.View => _view.ViewObject;

        /// <summary>
        /// 设置当前编辑器的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        void IVisionDriverParameterEditor.SetCfgInfo(byte[] data)
        {
            _view.SetData(data);
        }

        /// <summary>
        /// 获取当前编辑器的配置数据。
        /// </summary>
        /// <returns>配置数据字节数组。</returns>
        byte[] IVisionDriverParameterEditor.GetCfgInfo()
        {
            return _view.GetData();
        }
    }
}
