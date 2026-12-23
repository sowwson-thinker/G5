using Griffins.ImeIOT.Generic.ElectronicControl;
using System;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 通道编址约定（与现场 GKGIA 控件一致）：
    /// <list type="bullet">
    /// <item>本地输入/输出：沿用平台 CreateChannelID（ReadOnly/ReadWrite + 3 位位号），对应 D_000xx。</item>
    /// <item>CAN 扩展 IO：<c>C{node:000}{I|O}{bit:00}</c>，例如 C002I00 = 节点 2 输入 0；C001O05 = 节点 1 输出 5。</item>
    /// <item>模拟量：<c>A{channel:00}</c>，例如 A00 / A01。</item>
    /// </list>
    /// </summary>
    public static class LeadshineChannelMap
    {
        public static string CreateLocalChannelId(AnalogStateReadWriteMode mode, ushort bitno)
        {
            switch (mode)
            {
                case AnalogStateReadWriteMode.ReadWrite:
                    return ReadWriteModeConstStr.ReadWriteStr + bitno.ToString("000");
                case AnalogStateReadWriteMode.ReadOnly:
                    return ReadWriteModeConstStr.ReadOnlyStr + bitno.ToString("000");
                case AnalogStateReadWriteMode.WriteOnly:
                    return ReadWriteModeConstStr.WriteOnlyStr + bitno.ToString("000");
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        public static void SplitLocalChannelId(string channelId, out AnalogStateReadWriteMode mode, out ushort bitno)
        {
            string prefix = channelId.Substring(0, 2);
            string num = channelId.Length == 5 ? channelId.Substring(2, 3) : channelId.Substring(2);
            switch (prefix)
            {
                case ReadWriteModeConstStr.ReadOnlyStr: mode = AnalogStateReadWriteMode.ReadOnly; break;
                case ReadWriteModeConstStr.WriteOnlyStr: mode = AnalogStateReadWriteMode.WriteOnly; break;
                case ReadWriteModeConstStr.ReadWriteStr: mode = AnalogStateReadWriteMode.ReadWrite; break;
                default: throw new FormatException($"无法识别的本地通道 {channelId}");
            }
            bitno = Convert.ToUInt16(num);
        }

        public static string CreateCanChannelId(int node, bool input, int bit)
        {
            return $"C{node:000}{(input ? "I" : "O")}{bit:00}";
        }

        public static bool TryParseCanChannelId(string channelId, out int node, out bool input, out int bit)
        {
            node = 0; input = false; bit = 0;
            if (channelId == null || channelId.Length != 6 || channelId[0] != 'C') return false;
            if (!int.TryParse(channelId.Substring(1, 3), out node)) return false;
            char t = channelId[4];
            if (t != 'I' && t != 'O') return false;
            input = t == 'I';
            return int.TryParse(channelId.Substring(5, 2), out bit);
        }

        public static string CreateAnalogChannelId(int channel) => $"A{channel:00}";

        public static bool TryParseAnalogChannelId(string channelId, out int channel)
        {
            channel = -1;
            if (channelId == null || channelId.Length != 3 || channelId[0] != 'A') return false;
            return int.TryParse(channelId.Substring(1, 2), out channel);
        }
    }
}
