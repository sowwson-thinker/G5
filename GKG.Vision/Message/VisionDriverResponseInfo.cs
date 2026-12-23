using Griffins.ImeIOT.Generic.Vision;
using Griffins.PF;

namespace GKG.Vision
{
    public class VisionDriverResponseInfo : MutualInfoResponseBase
    {
        /// <summary>
        /// 视觉驱动
        /// </summary>
        public IVisionDriver VisionDriver { get; set; }
    }
}
