using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.Vision;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    public class VisionControlCmdBase
    {
        public VisionControlCmdBase(IVisionDriver vision)
        {
            _vision = vision;
        }
        protected IVisionDriver _vision;
    }
}
