using GF_Gereric;
using GKG.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;

[assembly: Plugin(MotionControlDefAttribute.PLUGINKIND_Str, "{1EE950C4-5BD0-4B63-928D-D4E63EEEC9F0}", "OpticalModule GMCMini MotionControl")]

namespace GKG.ElectronicControl.GMCMini
{
    [MotionControlDef(MorionControlCardIDs.GMCMini, new string[] { MotionControlCardCategoryContracts.CategoryBase } )]
    internal class GMCMiniMotionControlMain : GriffinsPluginMngClass, IMotionControlPlugin
    {
        #region IMotionControlPlugin 成员

        /// <summary>
        /// 运控卡名称
        /// </summary>

        string IMotionControlPlugin.Name => MotionControlDriverNames.GMCMini;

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
            return new MotionControlGMCMini();
        }

        IMotionControlDesignTime IMotionControlPlugin.CreateMotionControlDesignTime()
        {
            return new GMCMiniMotionControlDesignTime();
        }
        #endregion
    }
}

