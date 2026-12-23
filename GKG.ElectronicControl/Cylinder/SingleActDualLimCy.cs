using Griffins.ImeIOT.Generic.ElectronicControl;
using System.Text.Json;

namespace GKG
{
    namespace ElectronicControl
    {
        namespace General
        {
            /// <summary>
            /// 单控双限位气缸
            /// </summary>
            public class SingleActDualLimCy : CylinderBaseClass
            {
                /// <summary>
                /// 气缸缩回
                /// </summary>
                public override void Retract()
                {
                    controlStateIO.Write(false);

                    if (_ReadState(upperLimitStateIO, false, initParameters.CylinderDelay) && _ReadState(lowerLimitStateIO, true, initParameters.CylinderDelay))
                    {
                        base.OnRetractFinished();
                    }
                }

                /// <summary>
                /// 气缸伸出
                /// </summary>
                public override void Stretch()
                {
                    controlStateIO.Write(true);

                    if (_ReadState(upperLimitStateIO,true, initParameters.CylinderDelay) &&  _ReadState(lowerLimitStateIO, false, initParameters.CylinderDelay))
                    {
                        base.OnStretchFinished();
                    }
                }

                public override void SetStateIOInstanceList(List<IStateReadWrite> stateIOList)
                {
                    if(stateIOList == null || stateIOList.Count != 3)
                        throw new ArgumentException("SingleActDualLimCy SetStateIOInstanceList error: stateIOList is invalid!");
                    controlStateIO = stateIOList[0];
                    upperLimitStateIO = stateIOList[1];
                    lowerLimitStateIO = stateIOList[2];
                }

                protected override ECylinderPosType _GetCylinderPosType()
                {
                    if (lowerLimitStateIO.Read() == true && upperLimitStateIO.Read() == false)
                    {
                        return ECylinderPosType.Retract;
                    }
                    else if (lowerLimitStateIO.Read() == false && upperLimitStateIO.Read() == true)
                    {
                        return ECylinderPosType.Stretch;
                    }
                    else
                    {
                        return ECylinderPosType.Retract;
                    }
                }

                /// <summary>
                /// 气缸控制IO
                /// </summary>
                private IStateReadWrite controlStateIO;

                /// <summary>
                /// 气缸上限位IO
                /// </summary>
                private IStateReadWrite upperLimitStateIO;

                /// <summary>
                /// 气缸下限位IO
                /// </summary>
                private IStateReadWrite lowerLimitStateIO;  
            }
        }
    }
}