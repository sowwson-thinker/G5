using System.Diagnostics.CodeAnalysis;

namespace GKG.ElectronicControl.RFID.Protocol.Tray;

/// <summary>料盘上单个穴位的来料状态. 数值对应 GKG.Tray.V1 的状态码.</summary>
public enum TrayCavityStatus
{
    /// <summary>该穴位没有产品, 仍计入整盘穴位总数.</summary>
    Empty = 0,

    /// <summary>来料合格, 工站可根据分工选择加工.</summary>
    Ok = 1,

    /// <summary>来料不合格.</summary>
    Ng = 2
}

/// <summary>
/// 表示 Tray 标签上整盘产品的数据, 保留大板码、时间和每个穴位的来料状态.
/// 工站可用配方中的穴位编号查询状态, 报文中的明细顺序不影响查询结果.
/// </summary>
/// <remarks>写回时可复制穴位表并更新目标穴位, 编码器会按更新后的字段重新组装文本.</remarks>
/// <param name="BoardCode">时间字段之前的大板二维码文本, 长度由本盘报文决定.</param>
/// <param name="TimestampText">按协议格式校验过的时间原文, 读卡时保留前导零.</param>
/// <param name="Cavities">以标签上的穴位编号为键的整盘状态表, 编号从 1 开始.</param>
public sealed record TrayTagData(string BoardCode, string TimestampText,
    IReadOnlyDictionary<int, TrayCavityStatus> Cavities) : IRfidTagData
{
    /// <summary>用于追溯的读卡原文, 修改字段后仍保留读入时的内容.</summary>
    public string Raw { get; init; } = string.Empty;

    /// <summary>从整盘明细得到的穴位总数, 包括空穴.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public int CavityCount => Cavities.Count;

    /// <summary>按属性名读取大板码、时间文本、整盘穴位表或读卡原文.</summary>
    /// <typeparam name="T">期望的字段类型, 例如大板码使用 <see cref="string"/>.</typeparam>
    /// <param name="key">区分大小写的字段名, 支持 BoardCode、TimestampText、Cavities、CavityCount 和 Raw.</param>
    /// <param name="value">匹配到的字段值, 查找失败时返回类型默认值.</param>
    /// <returns>字段存在且可赋给指定类型时返回 true.</returns>
    public bool TryGetValue<T>(string key, [MaybeNullWhen(false)] out T value)
    {
        // 先按名称取得原始字段, 未知字段用 null 表示.
        object? field = key switch
        {
            nameof(BoardCode) => BoardCode,
            nameof(TimestampText) => TimestampText,
            nameof(Cavities) => Cavities,
            nameof(CavityCount) => CavityCount,
            nameof(Raw) => Raw,
            _ => null
        };
        // 仅在类型兼容时提供结果, 避免隐式转换改变编号或时间文本.
        if (field is T result)
        {
            value = result;
            return true;
        }
        value = default;
        return false;
    }
}