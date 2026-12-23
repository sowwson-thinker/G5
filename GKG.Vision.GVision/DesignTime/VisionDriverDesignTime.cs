using Griffins.ImeIOT.Generic.Vision;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Vision
{
    public class VisionDriverDesignTime : IVisionDriverDesignTime
    {
        private readonly GVisionConnectionHub? hub;
        public VisionDriverDesignTime() { }
        internal VisionDriverDesignTime(GVisionConnectionHub hub) => this.hub = hub;
        /// <summary>
        /// 创建控制面板编辑器。
        /// </summary>
        /// <returns>控制面板编辑器实例。</returns>
        IVisionControlPanelEditor IVisionDriverDesignTime.CreateControlPanelEditor()
        {
            return new VisionControlPanelEditor();
        }

        /// <summary>
        /// 创建电气配置编辑器。
        /// </summary>
        /// <returns>电气配置编辑器实例。</returns>
        IVisionElectricalConfigEditor IVisionDriverDesignTime.CreateElectricalConfigEditor()
        {
            return new VisionElectricalConfigEditor();
        }

        /// <summary>
        /// 创建出厂配置编辑器。
        /// </summary>
        /// <returns>出厂配置编辑器实例。</returns>
        IVisionFactoryConfigEditor IVisionDriverDesignTime.CreateFactoryConfigEditor()
        {
            return new VisionFactoryConfigEditor();
        }

        /// <summary>
        /// 创建初始化配置编辑器。
        /// </summary>
        /// <returns>初始化配置编辑器实例。</returns>
        IVisionInitializationConfigEditor IVisionDriverDesignTime.CreateInitializationConfigEditor()
        {
            return new VisionInitializationConfigEditor();
        }

        /// <summary>
        /// 创建配方配置编辑器。
        /// </summary>
        /// <returns>配方配置编辑器实例。</returns>
        IVisionRecipeConfigEditor IVisionDriverDesignTime.CreateRecipeConfigEditor()
        {
            return new VisionRecipeConfigEditor();
        }

        /// <summary>
        /// 获取 CameraShow 当前配置的相机别名列表。
        /// </summary>
        /// <returns>相机名称列表。</returns>
        List<string> IVisionDriverDesignTime.GetCameraList()
        {
            if (hub == null) return new List<string>();
            var request = new CameraCatalogParams { RequestId = Guid.NewGuid().ToString("N") };
            var result = hub.Execute<CameraCatalogParams, CameraCatalogResult>(VisionCmdIDs.GetCameraCatalog, -1, request, request.TimeoutMs);
            return result.TransportSucceeded && result.Response?.IsOk == true
                ? result.Response.Cameras.Select(camera => camera.CameraAlias).Where(alias => !string.IsNullOrWhiteSpace(alias)).ToList()
                : new List<string>();
        }
    }
}
