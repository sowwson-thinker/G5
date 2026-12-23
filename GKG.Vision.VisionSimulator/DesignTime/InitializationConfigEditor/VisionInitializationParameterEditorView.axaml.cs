using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;

namespace GKG.Vision
{
    internal partial class VisionInitializationParameterEditorView : UserControl, IVisionDriverParameterEditorView
    {
        private VisionDriverParameterEditorViewModelBase? _viewModel;

        /// <summary>
        /// 初始化初始化参数编辑视图。
        /// </summary>
        public VisionInitializationParameterEditorView()
        {
            // 页面使用 Gf 控件，必须在 XAML 装载前准备好设计系统令牌与控件主题
            VisionDesignSystem.EnsureInitialized();
            AvaloniaXamlLoader.Load(this);
            this.FindControl<Button>("ApplyButton")!.Click += ApplyButton_Click;
            this.FindControl<Button>("BrowseButton")!.Click += BrowseButton_Click;
        }

        public event EventHandler? AfterModify;

        public object ViewObject => this;

        /// <summary>
        /// 设置当前视图绑定的视图模型。
        /// </summary>
        /// <param name="viewModel">参数编辑视图模型。</param>
        public void SetViewModel(VisionDriverParameterEditorViewModelBase viewModel)
        {
            _viewModel = viewModel;
            DataContext = viewModel;
        }

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public void SetData(byte[] data)
        {
            _viewModel?.SetData(data);
        }

        /// <summary>
        /// 获取当前编辑后的配置数据。
        /// </summary>
        /// <returns>配置数据字节数组。</returns>
        public byte[] GetData()
        {
            return _viewModel?.GetData() ?? Array.Empty<byte>();
        }

        /// <summary>
        /// 处理应用按钮点击并提交修改。
        /// </summary>
        /// <param name="sender">事件发送者。</param>
        /// <param name="e">路由事件参数。</param>
        private void ApplyButton_Click(object? sender, RoutedEventArgs e)
        {
            if (_viewModel != null && _viewModel.TryApply())
            {
                AfterModify?.Invoke(this, EventArgs.Empty);
            }
        }

        // 浏览按钮点击，选择图像文件夹
        private void BrowseButton_Click(object? sender, RoutedEventArgs e)
        {
            // 事件处理器不能声明为 async void，异步逻辑交给独立的 Task 方法
            _ = browseFolderAsync();
        }

        // 打开系统文件夹选择框，选中后回填到路径输入框
        private async Task browseFolderAsync()
        {
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel is null)
            {
                return;
            }

            try
            {
                var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
                {
                    Title = "选择图像文件夹",
                    AllowMultiple = false,
                });

                if (folders.Count > 0 && _viewModel is VisionInitializationParameterEditorViewModel viewModel)
                {
                    viewModel.FolderPathInputViewModel.Text = folders[0].Path.LocalPath;
                }
            }
            catch (Exception ex)
            {
                // 选择器失败时保留原有路径，仅记录日志便于定位
                Trace.WriteLine($"[Vision] 选择图像文件夹失败: {ex.Message}");
            }
        }
    }
}
