using GF_Gereric;
using GKG.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;

[assembly: Plugin(MotionControlDefAttribute.PLUGINKIND_Str, "{82054B38-F6B2-49E0-80C7-9791D84820BB}", "OpticalModule Zmotion MotionControl")]

namespace GKG.ElectronicControl.Zmotion
{
    /// <summary>
    /// 正运动 ZMC 运控卡插件入口类
    /// 负责注册驱动名称、默认配置并创建 MotionControlZmc 实例
    /// </summary>
    [MotionControlDef(MorionControlCardIDs.Zmotion, new string[] { MotionControlCardCategoryContracts.CategoryBase, MotionControlCardCategoryContracts.CategoryA })]
    internal class ZmotionMotionControlMain : GriffinsPluginMngClass, IMotionControlPlugin
    {
        /// <summary>
        /// 运控卡显示名称
        /// </summary>
        string IMotionControlPlugin.Name => MotionControlDriverNames.Zmotion;

        /// <summary>
        /// 驱动标识名
        /// </summary>
        void IMotionControlPlugin.Init(string pluginFileName)
        {
        }

        IMotionControl IMotionControlPlugin.CreateMotionDriverObj()
        {
            return new MotionControlZmc();
        }

        IMotionControlDesignTime IMotionControlPlugin.CreateMotionControlDesignTime()
        {
            return new ZmotionMotionControlDesignTime();
        }
    }
}