using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    public class VisionInfomation
    {
        /// <summary>  
        /// 视觉名称   
        /// </summary>   
        public string VisionName { get; set; } = string.Empty;
        /// <summary>   
        /// 逻辑视觉GUID    
        /// </summary>  
        public Guid VisionGuid { get; set; }
        /// <summary>   
        /// 视觉驱动的GUID    
        /// </summary>  
        public VisionID VisionDriverGuid { get; set; }
    }
}
