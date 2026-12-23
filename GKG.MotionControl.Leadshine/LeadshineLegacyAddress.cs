using System;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>
    /// 旧工程 IO/模拟量地址格式转换：
    /// <list type="bullet">
    /// <item><c>D_00008</c>：本地板卡，3 位端口 + 2 位位号（这里只支持端口 0）</item>
    /// <item><c>C_00206</c>：CAN 节点 002，位 06</item>
    /// <item><c>C_00300</c>：CAN 节点 003，模拟量通道 00</item>
    /// </list>
    /// 转换为新驱动通道 ID：本地 <c>R000/W000</c>（沿用平台前缀）、CAN <c>C002I00/C002O00</c>、模拟量 <c>A00</c>。
    /// </summary>
    public static class LeadshineLegacyAddress
    {
        /// <summary>转换 DI/DO 地址。isInput 决定新通道是输入还是输出（旧地址本身不区分方向）。</summary>
        public static bool TryConvertState(string legacyAddress, bool isInput, out string channelId)
        {
            channelId = string.Empty;
            if (string.IsNullOrWhiteSpace(legacyAddress)) return false;
            string s = legacyAddress.Trim().Replace(" ", string.Empty).ToUpperInvariant();

            // D_00008 / D00008
            if (s.StartsWith("D_") || s.StartsWith("D"))
            {
                string digits = s.StartsWith("D_") ? s.Substring(2) : s.Substring(1);
                if (digits.Length < 2) return false;
                string bitPart = digits.Substring(digits.Length - 2);
                if (!int.TryParse(bitPart, out int bit) || bit < 0 || bit > 99) return false;
                channelId = LeadshineChannelMap.CreateLocalChannelId(
                    isInput ? Griffins.ImeIOT.Generic.ElectronicControl.AnalogStateReadWriteMode.ReadOnly
                            : Griffins.ImeIOT.Generic.ElectronicControl.AnalogStateReadWriteMode.ReadWrite,
                    (ushort)bit);
                return true;
            }

            // C_00206
            if (s.StartsWith("C_") || s.StartsWith("C"))
            {
                string digits = s.StartsWith("C_") ? s.Substring(2) : s.Substring(1);
                if (digits.Length < 5) return false;
                string nodePart = digits.Substring(0, digits.Length - 2);
                string bitPart = digits.Substring(digits.Length - 2);
                if (!int.TryParse(nodePart, out int node) || !int.TryParse(bitPart, out int bit)) return false;
                if (node <= 0 || bit < 0 || bit > 15) return false;
                channelId = LeadshineChannelMap.CreateCanChannelId(node, isInput, bit);
                return true;
            }

            return false;
        }

        /// <summary>转换模拟量地址，如 <c>C_00300</c> → node=3, channel=0。</summary>
        public static bool TryConvertAnalog(string legacyAddress, out int node, out int channel)
        {
            node = 0; channel = 0;
            if (string.IsNullOrWhiteSpace(legacyAddress)) return false;
            string s = legacyAddress.Trim().Replace(" ", string.Empty).ToUpperInvariant();
            if (!(s.StartsWith("C_") || s.StartsWith("C"))) return false;
            string digits = s.StartsWith("C_") ? s.Substring(2) : s.Substring(1);
            if (digits.Length < 5) return false;
            string nodePart = digits.Substring(0, digits.Length - 2);
            string chPart = digits.Substring(digits.Length - 2);
            return int.TryParse(nodePart, out node) && int.TryParse(chPart, out channel);
        }

        /// <summary>模拟量地址 → 驱动通道 ID（A00/A01…）。</summary>
        public static bool TryConvertAnalogChannelId(string legacyAddress, out string channelId)
        {
            channelId = string.Empty;
            if (!TryConvertAnalog(legacyAddress, out _, out int channel)) return false;
            channelId = LeadshineChannelMap.CreateAnalogChannelId(channel);
            return true;
        }
    }
}
