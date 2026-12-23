using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    public class SchemeBasicInfo
    {
        /// <summary>
        /// 方案ID
        /// </summary>
        public SchemeId SchemeId { get; set; } = new SchemeId();
        /// <summary>
        /// 方案名称
        /// </summary>
        public string Name { get; set; } = "";
        /// <summary>
        /// 方案描述
        /// </summary>
        public string Desc { get; set; } = "";
    }
}
