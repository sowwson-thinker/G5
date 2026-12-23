using GKG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.JsonG;

namespace GKG
{
    /// <summary>
    /// 线组
    /// </summary>
    public class LineGroup : TrajectoryLine
    {
        /// <summary>
        /// 线类型：线组
        /// </summary>
        public override LineType LineType => LineType.LineGroup;
        /// <summary>
        /// 线段集合
        /// </summary>
        [JsonConverter(typeof(SingleLineListJsonConverter))]
        public List<SingleLine> TrajectoryLines { get; set; } = new List<SingleLine>();
    }
}
