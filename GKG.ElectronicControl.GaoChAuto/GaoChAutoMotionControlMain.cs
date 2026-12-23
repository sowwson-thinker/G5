using GF_Gereric;
using Griffins.ImeIOT.Generic.MotionControl;

[assembly: Plugin(MotionControlDefAttribute.PLUGINKIND_Str, "{7A744903-3456-47AB-BFB8-0D94B093FC17}", "OpticalModule GaoChAuto MotionControl")]

namespace GKG.ElectronicControl
{
    [MotionControlDef(MorionControlCardIDs.GaoChAuto, new string[]{ MotionControlCardCategoryContracts.CategoryBase, MotionControlCardCategoryContracts.CategoryA})]
    internal class GaoChAutoMotionControlMain : GriffinsPluginMngClass, IMotionControlPlugin
    {

        #region IMotionControlPlugin 成员

        /// <summary>
        /// 运控卡名称
        /// </summary>
        string IMotionControlPlugin.Name => MotionControlDriverNames.GaoChAuto;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="pluginFileName">插件文件路径</param>
        void IMotionControlPlugin.Init(string pluginFileName)
        {

        }

        /// <summary>
        /// 创建运控卡接口实例
        /// </summary>
        /// <returns>运控卡接口实例</returns>

        IMotionControl IMotionControlPlugin.CreateMotionDriverObj()
        {
            return new MotionControlGaoChAuto();
        }

        IMotionControlDesignTime IMotionControlPlugin.CreateMotionControlDesignTime()
        {
            return new GaoChAutoMotionControlDesignTime();
        }
        #endregion
    }
}

