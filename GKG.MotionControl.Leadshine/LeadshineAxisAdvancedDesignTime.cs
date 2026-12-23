using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using GF_Gereric;
using Griffins.ImeIOT.Generic.MotionControl;
using System;
using System.Threading.Tasks;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 轴驱动高级参数设计时对象（供"电气管理→轴配置→轴驱动高级参数"调用）。
    /// </summary>
    internal sealed class LeadshineAxisAdvancedDesignTime : IMotionAxis
    {
        private LeadshineAxisAdvancedConfig _config = new();

        byte[] IMotionAxis.GetConfigInfo() => JsonObjConvert.ToJSonBytes(_config);

        void IMotionAxis.SetConfigInfo(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                _config = new LeadshineAxisAdvancedConfig();
                return;
            }
            try
            {
                _config = JsonObjConvert.FromJSonBytes<LeadshineAxisAdvancedConfig>(data) ?? new LeadshineAxisAdvancedConfig();
            }
            catch
            {
                _config = new LeadshineAxisAdvancedConfig();
            }
        }

        async Task IMotionAxis.Edit(object owner)
        {
            var ownerWindow = owner as Window;
            ownerWindow ??= (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
            if (ownerWindow == null) return;

            var editable = _config.Clone();
            var window = new LeadshineAxisAdvancedWindow { DataContext = editable };
            bool result = await window.ShowDialog<bool>(ownerWindow);
            if (result)
            {
                _config = editable;
            }
        }
    }
}
