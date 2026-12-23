using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG
{
    public class TrajectoryDot : TrajectoryData
    {
        public override TrajectoryType TrajectoryType => TrajectoryType.Dot;
        /// <summary>
        /// 位置
        /// </summary>
        public AxisConstantValues[] Position { get; set; } = new AxisConstantValues[0];
    }
}
