using GKG.ElectronicControl;
using GKG.Robot;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.MotionCalc;
using Griffins.ImeIOT.Generic.MotionControl;

namespace GKG
{
    namespace MotionControl
    {
        // A类运控机械手
        public class CategoryARobot : BasicRobot, IDevControlCmdExecutor
        {
            protected override MotionControlCategoryID GetMotionControlCategoryID()
            {
                return new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA);
            }
            protected override IDevControlCmd _CreateDevControlCmdFactory(string cmdID, DevControlCmd_Param_Base param)
            {
                switch (cmdID)
                {
                    case DevControlCategoryACmdIDs.ContinuousInterpolationMotion:
                        return new ContinuousInterpolationMotion(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCategoryACmdIDs.PositionComparison2D:
                        return new PositionComparison2D(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCategoryACmdIDs.ManualPositionComparison:
                        return new ManualPositionComparison(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    case DevControlCategoryACmdIDs.StopManualPositionComparison:
                        return new StopPositionComparison(IMotionControl, logicAxisesPhysicalAxisBindInfo);
                    default:
                        return base._CreateDevControlCmdFactory(cmdID, param);
                }
            }
        }
    }
}