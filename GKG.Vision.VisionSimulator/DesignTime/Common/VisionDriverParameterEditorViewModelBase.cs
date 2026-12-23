using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace GKG.Vision
{
    internal abstract class VisionDriverParameterEditorViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// 当前配置数据字节数组。
        /// </summary>
        protected byte[] _data = Array.Empty<byte>();

        private string _text = string.Empty;

        /// <summary>
        /// 初始化参数编辑视图模型基类。
        /// </summary>
        /// <param name="title">编辑器标题。</param>
        protected VisionDriverParameterEditorViewModelBase(string title)
        {
            Title = title;
        }

        public string Title { get; }

        public string Text
        {
            get => _text;
            set
            {
                if (_text == value)
                {
                    return;
                }

                _text = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public virtual void SetData(byte[] data)
        {
            _data = data?.ToArray() ?? Array.Empty<byte>();
            Text = _data.Length == 0 ? string.Empty : Encoding.UTF8.GetString(_data);
        }

        /// <summary>
        /// 获取当前配置数据。
        /// </summary>
        /// <returns>配置数据字节数组。</returns>
        public virtual byte[] GetData()
        {
            return _data.ToArray();
        }

        /// <summary>
        /// 将当前编辑内容应用到配置数据。
        /// </summary>
        /// <returns>始终返回 <see langword="true"/>。</returns>
        public virtual bool TryApply()
        {
            _data = string.IsNullOrEmpty(Text) ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(Text);
            return true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// 触发属性变更通知。
        /// </summary>
        /// <param name="propertyName">属性名称。</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
