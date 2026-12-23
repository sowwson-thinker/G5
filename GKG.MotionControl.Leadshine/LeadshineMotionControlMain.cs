using GF_Gereric;
using Griffins.ImeIOT.Generic.MotionControl;

[assembly: Plugin(MotionControlDefAttribute.PLUGINKIND_Str, "{62F3C196-A290-42A2-871D-170BFC7B8799}", "OpticalModule Leadshine MotionControl")]

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 雷赛 PCI-3C00 运控卡插件入口。
    /// 一期只声明 CategoryBase；A 类功能实现后再追加 MotionControlCardCategoryContracts.CategoryA。
    /// </summary>
    [MotionControlDef(LeadshineMotionControlIds.CardId, new string[] { MotionControlCardCategoryContracts.CategoryBase })]
    internal class LeadshineMotionControlMain : GriffinsPluginMngClass, IMotionControlPlugin
    {
        string IMotionControlPlugin.Name => LeadshineMotionControlIds.Name;

        void IMotionControlPlugin.Init(string pluginFileName)
        {
        }

        IMotionControl IMotionControlPlugin.CreateMotionDriverObj() => new MotionControlLeadshine();

        IMotionControlDesignTime IMotionControlPlugin.CreateMotionControlDesignTime() => new LeadshineMotionControlDesignTime();
    }
}
