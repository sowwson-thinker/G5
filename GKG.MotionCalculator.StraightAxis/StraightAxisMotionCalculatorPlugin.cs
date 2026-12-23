using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.MotionCalc;
[assembly: Plugin(MotionCalculatorDefAttribute.PLUGINKIND_Str, "{7FB95B43-C89C-4363-9F8A-5EA144D67B2A}", "StraightAxis MotionCalculator Plugin")]

namespace GKG
{
    namespace MotionControl
    {
        [MotionCalculatorDef(MotionCalculatorIDs.StraightAxis, nameof(CalculationTypeConstants.General), nameof(TypeOfMechStructure.Straight))]
        internal class StraightAxisMotionCalculatorPlugin : GriffinsPluginMngClass, IMotionCalculatorPlugin
        {

            string IMotionCalculatorPlugin.Name => MotionCalculatorDriverNames.StraightAxis;

            CalculatorObjInfoList IMotionCalculatorPlugin.CalculatorObjInfos => new CalculatorObjInfoList
            {
                new CalculatorObjInfo
                {
                    CalcObjID = new CalculatorObjID("{D2CBBF3F-95F7-456B-837A-A10C91E4FBFF}"),
                    CalcObjName = "通用直线单轴"
                }
            };

            void IMotionCalculatorPlugin.Init(string pluginFileName)
            {
            }

            IMotionCalculatorDriver IMotionCalculatorPlugin.CreateMotionCalculatorDriverObj()
            {
                return new StraightAxisMotionCalculatorDriver();
            }
        }
    }
}
