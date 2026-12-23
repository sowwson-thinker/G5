using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace GKG.ElectronicControl.RFID.Protocol.Tray;

/// <summary>
/// 解析和组装 GKG 料盘协议 V1 标签. 报文依次包含大板码, 时间, 穴位总数和逐穴状态.
/// 例如 <c>A261217153000*_2_U:2-0;1-1</c> 表示大板 A 有两个穴位, 2 号为空, 1 号合格.
/// </summary>
/// <remarks>
/// 读取时允许明细乱序, 每个穴位编号必须恰好出现一次. 写回时按编号升序生成明细.
/// 编解码器保留整盘状态, 工站根据自己的盘位映射选择要加工的产品.
/// </remarks>
public sealed class GkgTrayV1Codec : IRfidTagCodec
{
    public const string Id = "GKG.Tray.V1";

    public static RfidProtocolInfo Info { get; } = new
        (Id,
        "GKG_RFID_Tray_V1",
        "描述Tray当前穴位加工状态.");

    /// <summary>当前实例实现的协议标识, 供工厂核对注册结果.</summary>
    public string ProtocolId => Id;

    private const string TimestampFormat = "yyMMddHHmmss";
    private const string CountSeparator = "*_";
    private const string DetailsSeparator = "_U:";
    private const char ItemSeparator = ';';
    private const char StatusSeparator = '-';
    private const string StatusCodes = "012";

    /// <summary>从标签原文提取大板码和时间, 逐条校验穴位并生成整盘状态表.</summary>
    /// <param name="raw">功能头返回的完整标签文本.</param>
    /// <param name="data">成功时返回 <see cref="TrayTagData"/>, 失败时为 null.</param>
    /// <param name="error">首个校验失败的原因, 成功时为空字符串.</param>
    /// <returns>报文头和全部穴位明细都符合协议时返回 true.</returns>
    public bool TryParse(string? raw, [NotNullWhen(true)] out IRfidTagData? data, out string error)
    {
        data = null;
        if (string.IsNullOrWhiteSpace(raw))
        {
            error = "RFID 报文为空.";
            return false;
        }

        // 数量分隔符的位置也是时间字段的结束边界.
        int separator = raw.IndexOf(CountSeparator, StringComparison.Ordinal);
        // 大板码长度可变, 从时间末尾按格式长度回推起始位置.
        int timestampStart = separator - TimestampFormat.Length;
        if (timestampStart <= 0)
        {
            error = $"大板码或时间缺失, 或未找到数量标记 {CountSeparator}.";
            return false;
        }

        // 时间之前的完整大板码, 保留原有前导零.
        string boardCode = raw[..timestampStart];
        // 固定长度的时间原文, 仅校验日期有效性.
        string timestamp = raw[timestampStart..separator];
        if (!ValidatePrefix(boardCode, timestamp, out error)) return false;

        // 总数只对本盘有效, 不缓存为协议设置.
        int countStart = separator + CountSeparator.Length;
        int countEnd = raw.IndexOf(DetailsSeparator, countStart, StringComparison.Ordinal);
        if (countEnd < 0 || !TryParsePositiveInt(raw.AsSpan(countStart, countEnd - countStart), out int count))
        {
            error = "穴位数量格式错误, 预期为 *_正整数_U:.";
            return false;
        }

        // 以标签编号为键暂存状态, 全部校验通过后才公开给调用方.
        var cavities = new Dictionary<int, TrayCavityStatus>();
        // 每个 item 表示一个穴位, 例如 12-1.
        foreach (var item in raw[(countEnd + DetailsSeparator.Length)..].Split(ItemSeparator))
        {
            // 末两位是分隔符和状态码, 前面的数字组成从 1 开始的穴位编号 id.
            if (item.Length < 3 || item[^2] != StatusSeparator ||
                !TryParsePositiveInt(item.AsSpan(0, item.Length - 2), out int id) || id > count)
            {
                error = $"第 {cavities.Count + 1} 条穴位编号或格式错误.";
                return false;
            }
            int status = StatusCodes.IndexOf(item[^1]);
            if (status < 0)
            {
                error = $"穴位 {id} 的状态码无效.";
                return false;
            }
            if (!cavities.TryAdd(id, (TrayCavityStatus)status))
            {
                error = $"穴位 {id} 重复.";
                return false;
            }
        }

        // 已校验范围和唯一性, 数量一致即覆盖全部穴位.
        if (cavities.Count != count)
        {
            error = $"穴位明细不完整, 预期 {count} 条, 实际 {cavities.Count} 条.";
            return false;
        }

        data = new TrayTagData(boardCode, timestamp, cavities.AsReadOnly()) { Raw = raw };
        return true;
    }

    /// <summary>根据整盘穴位明细组装文本, 保留读卡原文供追溯.</summary>
    /// <param name="data">包含全部穴位状态的 <see cref="TrayTagData"/>.</param>
    /// <returns>按穴位编号升序排列的标签文本, 不含区域填充字节.</returns>
    /// <exception cref="ArgumentException">数据类型不匹配, 报文头无效或穴位表不完整、状态无效.</exception>
    public string Encode(IRfidTagData data)
    {
        // tray 提供 Tray 专用字段, 其他协议的结果不能直接写入.
        if (data is not TrayTagData tray)
            throw new ArgumentException("Tray 协议需要 TrayTagData.", nameof(data));
        // 复用读卡的校验规则, 将失败原因传递给写卡调用方.
        if (!ValidatePrefix(tray.BoardCode, tray.TimestampText, out var error))
            throw new ArgumentException(error, nameof(data));
        if (tray.Cavities is not { Count: > 0 } cavities)
            throw new ArgumentException("整盘穴位明细不能为空.", nameof(data));

        int count = cavities.Count;
        var text = new StringBuilder(tray.BoardCode).Append(tray.TimestampText)
            .Append(CountSeparator).Append(count.ToString(CultureInfo.InvariantCulture)).Append(DetailsSeparator);
        // 按标签编号遍历整盘, 保证写回顺序与字典的插入顺序无关.
        for (int id = 1; id <= count; id++)
        {
            // 状态值将作为状态码表的下标, 先确认穴位存在且状态有效.
            if (!cavities.TryGetValue(id, out var status) || (uint)status >= StatusCodes.Length)
                throw new ArgumentException($"穴位 {id} 缺失或状态无效.", nameof(data));
            if (id > 1) text.Append(ItemSeparator);
            text.Append(id.ToString(CultureInfo.InvariantCulture)).Append(StatusSeparator)
                .Append(StatusCodes[(int)status]);
        }
        return text.ToString();
    }

    private static bool TryParsePositiveInt(ReadOnlySpan<char> text, out int value)
    {
        value = 0;
        return !text.ContainsAnyExceptInRange('0', '9') &&
            int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0;
    }

    /// <summary>校验大板码与时间, 确保读写两端能按同一规则划分字段.</summary>
    /// <param name="boardCode">非空且不含数量分隔符的大板码.</param>
    /// <param name="timestamp">与协议定长格式一致的日期时间文本.</param>
    /// <param name="error">校验失败的具体原因, 成功时为空字符串.</param>
    /// <returns>两个字段均有效时返回 true.</returns>
    private static bool ValidatePrefix(string boardCode, string timestamp, out string error)
    {
        if (string.IsNullOrWhiteSpace(boardCode) || boardCode.Contains(CountSeparator, StringComparison.Ordinal))
        {
            error = "大板码为空或包含数量分隔符.";
            return false;
        }
        if (timestamp?.Length != TimestampFormat.Length ||
            !DateTime.TryParseExact(timestamp, TimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            error = $"时间不符合 {TimestampFormat} 或日期无效.";
            return false;
        }
        error = string.Empty;
        return true;
    }
}