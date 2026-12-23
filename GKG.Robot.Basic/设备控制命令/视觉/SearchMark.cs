using GKG.ElectronicControl;
using GKG.Vision;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.Vision;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    internal class SearchMark : VisionControlCmdBase, IDevControlCmd
    {
        public SearchMark(IVisionDriver vision) : base(vision)
        {

        }
        string IDevControlCmd.CmdID => DevControlCmdIDs.SearchMark;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            if (param != null && param is SearchMark_Param searchMark_Param)
            {
                return new SearchMark_Response(new SearchMarkResult());
                //return new SearchMark_Response((SearchMarkResult)_vision.ExecCmd(VisionCmdIDs.SearchMark, searchMark_Param.CommandParam));
            }
            throw new Exception("执行Mark指令但无Mark参数");
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
