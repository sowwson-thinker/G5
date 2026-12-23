using GKG.ElectronicControl;
using Griffins.ImeIOT.Generic.DevControlCmd;

namespace GKG.Robot
{
    /// <summary>
    /// 连续插补参数
    /// </summary>
    public class ContinuousInterpolationMotion_Param : DevControlCmd_Param_Base
    {
        public ContinuousInterpolationMotionCmdParam CommandParam {  get; set; }
        public ContinuousInterpolationMotion_Param(ContinuousInterpolationMotionCmdParam commandParam)
        {
            CommandParam = commandParam;
        }
    }
    public class PositionComparison2D_Param : DevControlCmd_Param_Base
    {
        public PositionComparison2DCmdParam CommandParam { get; set; }
        public PositionComparison2D_Param(PositionComparison2DCmdParam commandParam)
        {
            CommandParam = commandParam;
        }
    }
    public class ManualPositionComparison_Param : DevControlCmd_Param_Base
    {
        public ManualPositionComparisonCmdParam CommandParam { get; set; }
        public ManualPositionComparison_Param(ManualPositionComparisonCmdParam commandParam)
        {
            CommandParam = commandParam;
        }
    }
    public class StopPositionComparison_Param : DevControlCmd_Param_Base
    {
        public StopManualPositionComparisonCmdParam CommandParam { get; set; }
        public StopPositionComparison_Param(StopManualPositionComparisonCmdParam commandParam)
        {
            CommandParam = commandParam;
        }
    }

}
