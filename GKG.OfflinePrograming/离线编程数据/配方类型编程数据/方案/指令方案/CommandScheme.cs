using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    /// <summary>
    /// 指令配置方案
    /// </summary>
    public class CommandScheme
    {
        /// <summary>
        /// 方案基本信息
        /// </summary>
        public SchemeBasicInfo SchemeBasicInfo { get; set; } = new SchemeBasicInfo();

        /// <summary>
        /// 指令配置信息
        /// </summary>
        public CmdTypeCfgInfo CmdTypeCfgInfo { get; set; } = new CmdTypeCfgInfo();
    }
    /// <summary>
    /// 指令配置方案列表
    /// </summary>
    public class CommandSchemeList : List<CommandScheme>
    {

    }
}
