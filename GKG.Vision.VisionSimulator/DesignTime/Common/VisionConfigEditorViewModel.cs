using Griffins.ImeIOT.Generic.Vision;
using System.Collections.Generic;

namespace GKG.Vision
{
    internal abstract class VisionConfigEditorViewModel
    {
        private readonly Dictionary<string, IVisionDriverParameterEditor> _editors = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 初始化配置编辑器视图模型。
        /// </summary>
        /// <param name="editorName">默认编辑器名称。</param>
        protected VisionConfigEditorViewModel(string editorName)
        {
            EditorName = editorName;
        }

        public string EditorName { get; }

        /// <summary>
        /// 根据控件标识获取对应的参数编辑器。
        /// </summary>
        /// <param name="controlID">控件标识。</param>
        /// <returns>参数编辑器实例。</returns>
        public IVisionDriverParameterEditor GetControlByID(string controlID)
        {
            string key = string.IsNullOrWhiteSpace(controlID) ? EditorName : controlID;
            if (!_editors.TryGetValue(key, out IVisionDriverParameterEditor? editor))
            {
                editor = CreateParameterEditor();
                _editors[key] = editor;
            }

            return editor;
        }

        /// <summary>
        /// 创建参数编辑器实例。
        /// </summary>
        /// <returns>参数编辑器实例。</returns>
        protected abstract IVisionDriverParameterEditor CreateParameterEditor();
    }
}
