using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.MotionCalc;
[assembly: Plugin(MotionCalculatorDefAttribute.PLUGINKIND_Str, "{FD181601-1789-4D8B-B038-770F9204A7C0}", "XYZ_xyz MotionCalculator Plugin")]

namespace GKG
{
    namespace MotionControl
    {
        [MotionCalculatorDef(MotionCalculatorIDs.XYZ_xyz, nameof(CalculationTypeConstants.Dispense), nameof(TypeOfMechStructure.XYZ_xyz))]
        internal class XYZ_xyzMotionCalculatorPlugin : GriffinsPluginMngClass, IMotionCalculatorPlugin
        {
            string IMotionCalculatorPlugin.Name => MotionCalculatorDriverNames.XYZ_xyz;

            CalculatorObjInfoList IMotionCalculatorPlugin.CalculatorObjInfos => new CalculatorObjInfoList
            {
                new CalculatorObjInfo
                {
                    CalcObjID = new CalculatorObjID("{7D797124-0C42-46B0-8361-F2BCCF541E8E}"),
                    CalcObjName = "通用XYZ_xyz"
                }
            };

            void IMotionCalculatorPlugin.Init(string pluginFileName)
            {
            }

            IMotionCalculatorDriver IMotionCalculatorPlugin.CreateMotionCalculatorDriverObj()
            {
                return new XYZ_xyzMotionCalculatorDriver();
            }
        }
    }
}
