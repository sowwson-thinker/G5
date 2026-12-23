using System.Diagnostics;
using Avalonia;
using Avalonia.Styling;
using Griffins.DesighSystemControl;

namespace GKG.Vision
{
    /// <summary>
    /// 视觉设计时页面的设计系统初始化器。
    /// </summary>
    internal static class VisionDesignSystem
    {
        // 防止多线程同时重复装载设计系统
        private static readonly object _lock = new();

        // 标记设计系统是否已经装载完成
        private static bool _initialized;

        /// <summary>
        /// 确保设计系统令牌与控件主题已装载。
        /// </summary>
        internal static void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            lock (_lock)
            {
                if (_initialized)
                {
                    return;
                }

                // Application 尚未创建时无法装载资源，后续创建视图时再试
                Application? app = Application.Current;
                if (app is null)
                {
                    return;
                }

                try
                {
                    ThemeVariant? requestedTheme = app.RequestedThemeVariant;
                    if (requestedTheme is null)
                    {
                        GfDesignSystemBootstrap.Initialize();
                    }
                    else
                    {
                        // 跟随宿主当前明暗主题装载，装载后恢复宿主原有的主题请求
                        string themeMode = app.ActualThemeVariant == ThemeVariant.Dark ? "Dark" : "Light";
                        GfDesignSystemBootstrap.Initialize(themeMode);

                        if (app.RequestedThemeVariant != requestedTheme)
                        {
                            app.RequestedThemeVariant = requestedTheme;
                        }
                    }

                    _initialized = true;
                }
                catch (Exception ex)
                {
                    // 装载失败不阻断页面创建，但保留日志便于定位
                    Trace.WriteLine($"[Vision] 设计系统主题装载失败: {ex.Message}");
                }
            }
        }
    }
}
