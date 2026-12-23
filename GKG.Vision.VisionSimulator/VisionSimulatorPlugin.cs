using GF_Gereric;
using Griffins.ImeIOT.Generic.Vision;
[assembly: Plugin(VisionDefAttribute.PLUGINKIND_Str, "{1D7928A5-5051-4D93-B308-57BEF0348EB4}", "OpticalModule VisionSimulator Plugin")]

namespace GKG
{
    namespace Vision
    {
        /// <summary>
        /// GVision 插件入口。
        /// </summary>
        [VisionDef(VisionDriverIDs.VisionSimulator, VisionDriverNames.VisionSimulator)]
        internal class GVisionPlugin : GriffinsPluginMngClass, IVisionPlugin
        {

            string IVisionPlugin.Name => VisionDriverNames.VisionSimulator;

            /// <summary>
            /// 初始化插件。
            /// </summary>
            /// <param name="pluginFileName">插件文件名。</param>
            void IVisionPlugin.Init(string pluginFileName)
            {
            }

            /// <summary>
            /// 创建视觉驱动对象。
            /// </summary>
            /// <returns>视觉驱动实例。</returns>
            IVisionDriver IVisionPlugin.CreateVisionDriverObj()
            {
                return new VisionSimulatorDriver();
            }

            /// <summary>
            /// 创建设计时驱动对象。
            /// </summary>
            /// <returns>设计时驱动实例。</returns>
            IVisionDriverDesignTime IVisionPlugin.CreateVisionDriverDesignTimeObj()
            {
                return new VisionDriverDesignTime();
            }

            /// <summary>
            /// 创建前端视觉服务对象。
            /// </summary>
            /// <returns>前端视觉服务实例。</returns>
            IFrontendVisionService? IVisionPlugin.CreateFrontendVisionServiceObj()
            {
                return new FrontendVisionService();
            }
        }
    }
}
