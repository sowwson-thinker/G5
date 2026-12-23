using GKG.ElectronicControl;
using Griffins.ImeIOT.Generic.DevControlCmd;

namespace GKG.Robot
{
    public class ContinuousInterpolationMotion_Response : DevControlCmd_Response_Base
    {
        public ContinuousInterpolationMotionCommandResponse Response { get; set; }
        public ContinuousInterpolationMotion_Response(ContinuousInterpolationMotionCommandResponse response)
        {
            Response = response;
        }
    }
    public class PositionComparison2D_Response : DevControlCmd_Response_Base
    {
        public PositionComparison2DCommandResponse Response { get; set; }
        public PositionComparison2D_Response(PositionComparison2DCommandResponse response)
        {
            Response = response;
        }
    }
    public class ManualPositionComparison_Response : DevControlCmd_Response_Base
    {
        public ManualPositionComparisonCommandResponse Response { get; set; }
        public ManualPositionComparison_Response(ManualPositionComparisonCommandResponse response)
        {
            Response = response;
        }
    }
    public class StopPositionComparison_Response : DevControlCmd_Response_Base
    {
        public StopManualPositionComparisonCommandResponse Response { get; set; }
        public StopPositionComparison_Response(StopManualPositionComparisonCommandResponse response)
        {
            Response = response;
        }
    }
}
