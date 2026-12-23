using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.MotionCalc;

namespace GKG
{
    namespace MotionControl
    {
        public class StraightAxisMotionCalculatorDriver : IMotionCalculatorDriver
        {
            public static int calculationTypeConstant = TypeOfMechStructure.Straight;
            void IMotionCalculatorDriver.Init()
            {

            }
            MotionCalc_Cmd_Response_Base IMotionCalculatorDriver.Calculate(MotionCalc_Cmd_Param_Base motionCalculationParameters, CalculatorObjID calcObjID)
            {
                if (motionCalculationParameters == null)
                    throw new Exception();
                MotionTrajectory retMotionTraj = new MotionTrajectory();
                int size = ((MotionCalculationParameters)motionCalculationParameters).ProductProcessingTrajectory.Length;
                if (size <= 0)
                    throw new Exception();
                retMotionTraj.MotionInstructions = new MotionInstructionBase[size];
                int idx = 0;
                retMotionTraj.SequenceType = MotionTrajectorySequenceTypeConstants.StepByStep;
                foreach (var motionItem in ((MotionCalculationParameters)motionCalculationParameters).ProductProcessingTrajectory)
                {
                    if (motionItem.IsProcessing == false)
                    {
                        NonProcessingTrajectory nonProcessingTrajectory = motionItem as NonProcessingTrajectory;
                        if (nonProcessingTrajectory == null)
                            throw new Exception();
                        retMotionTraj.ControlParameters = nonProcessingTrajectory.NonProcessingParameters;
                        if (nonProcessingTrajectory.MotionTrajectory.TrajectoryType == MotionTrajectoryType.Dot)
                        {
                            DotMotionTrajectory? dotMotionTrajectory = nonProcessingTrajectory.MotionTrajectory as DotMotionTrajectory;
                            if (dotMotionTrajectory == null)
                                throw new Exception();
                            Point pointMotionInstruction = new Point();
                            NonProcessingTrajectoryParameters? parameters = nonProcessingTrajectory.NonProcessingParameters;
                            if (!parameters.HasValue)
                                throw new Exception();
                            pointMotionInstruction.Acceleration = parameters.Value.Acceleration;
                            pointMotionInstruction.Speed = parameters.Value.MaxSpeed;
                            pointMotionInstruction.TargetPosition = dotMotionTrajectory.TargetPoint.Position;
                            MotionInstruction motionInstruction = new MotionInstruction();
                            retMotionTraj.MotionInstructions[idx++] = pointMotionInstruction;
                        }
                        else
                        {
                            throw new Exception();
                        }
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
                return retMotionTraj;
            }

            public MotionTrajectory Calculate(Dictionary<string, MotionCalculationParameters> motionCalculationParameters)
            {
                return new MotionTrajectory();
            }


        }
    }
}
