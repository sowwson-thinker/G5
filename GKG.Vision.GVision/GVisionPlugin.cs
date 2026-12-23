using GF_Gereric;
using ShareMemRPCLite;
using Griffins.ImeIOT.Generic.Vision;
[assembly: Plugin(VisionDefAttribute.PLUGINKIND_Str, "{CA6F7495-6073-4C49-BB45-28FBF0F38D71}", "OpticalModule GVision Plugin")]

namespace GKG
{
    namespace Vision
    {
        /// <summary>
        /// GVision 插件入口。
        /// </summary>
        [VisionDef(VisionDriverIDs.Gvision, VisionDriverNames.Gvision)]
        internal class GVisionPlugin : GriffinsPluginMngClass, IVisionPlugin
        {
            private readonly Lazy<GVisionConnectionHub> connectionHub = new(() => new GVisionConnectionHub());

            string IVisionPlugin.Name => VisionDriverNames.Gvision;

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
                return new GVisionDriver(connectionHub.Value);
            }

            /// <summary>
            /// 创建设计时驱动对象。
            /// </summary>
            /// <returns>设计时驱动实例。</returns>
            IVisionDriverDesignTime IVisionPlugin.CreateVisionDriverDesignTimeObj()
            {
                return new VisionDriverDesignTime(connectionHub.Value);
            }

            /// <summary>
            /// 创建前端视觉服务对象。
            /// </summary>
            /// <returns>前端视觉服务实例。</returns>
            IFrontendVisionService? IVisionPlugin.CreateFrontendVisionServiceObj()
            {
                return new FrontendVisionService(connectionHub.Value);
            }
        }
    }
}
