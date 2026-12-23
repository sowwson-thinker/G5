using Griffins;
using Griffins.ImeIOT.Generic;
using Griffins.PF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Vision
{
    public class VisionDriverRequestInfo : MutualInfoBase
    {
        /// <summary>
        /// 互斥消息种类ID。
        /// </summary>
        public static readonly GriffinsInfoKindID InfoKindID = new GriffinsInfoKindID("{0E215947-7B00-406F-A674-0185AF240D00}");

        /// <summary>
        /// 创建空消息实例，供反序列化使用。
        /// </summary>
        public VisionDriverRequestInfo()
        {

        }

        public VisionDriverRequestInfo(VisionID visionDriverGuid)
        {
            this.VisionDriverGuid = visionDriverGuid;
        }
        public VisionID VisionDriverGuid {  get; set; }
    }

}
