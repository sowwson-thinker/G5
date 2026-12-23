using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.MotionCalc;
[assembly: Plugin(MotionCalculatorDefAttribute.PLUGINKIND_Str, "{B47F298C-18A3-4E16-BEF1-69E14C54A638}", "Plane MotionCalculator Plugin")]

namespace GKG
{
    namespace MotionControl
    {
        [MotionCalculatorDef(MotionCalculatorIDs.Plane, nameof(CalculationTypeConstants.General), nameof(TypeOfMechStructure.Plane))]
        internal class PlaneMotionCalculatorPlugin : GriffinsPluginMngClass, IMotionCalculatorPlugin
        {

            string IMotionCalculatorPlugin.Name => MotionCalculatorDriverNames.Plane;

            CalculatorObjInfoList IMotionCalculatorPlugin.CalculatorObjInfos => new CalculatorObjInfoList
            {
                new CalculatorObjInfo
                {
                    CalcObjID = new CalculatorObjID("{5DD0CB83-3B1F-4DCF-9AA5-866B0E26415E}"),
                    CalcObjName = "通用平面计算"
                }
            };

            void IMotionCalculatorPlugin.Init(string pluginFileName)
            {
            }

            IMotionCalculatorDriver IMotionCalculatorPlugin.CreateMotionCalculatorDriverObj()
            {
                return new PlaneMotionCalculatorDriver();
            }
        }
    }
}
