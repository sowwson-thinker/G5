using System.Diagnostics.CodeAnalysis;

namespace GKG.ElectronicControl.RFID.Protocol;

/// <summary>
/// 在 RFID 标签文本与协议数据对象之间转换. 读卡后解析一次, 各工站可共享解析结果.
/// </summary>
/// <remarks>
/// 协议 ID 确定报文格式. 在制盘沿用读卡时的协议 ID 写回.
/// 设备通信和字节编码由调用方处理.
/// </remarks>
public interface IRfidTagCodec
{
    /// <summary>配方用来选择标签格式的协议 ID, 与读头型号相互独立.</summary>
    string ProtocolId { get; }

    /// <summary>按协议解析并校验整条标签报文.</summary>
    /// <param name="raw">读卡完成事件中 Data 字段的原始文本.</param>
    /// <param name="data">成功时返回完整结果, 失败时为 <see langword="null"/>.</param>
    /// <param name="error">失败时说明格式错误的原因, 成功时为空字符串.</param>
    /// <returns>报文符合当前协议时返回 <see langword="true"/>.</returns>
    bool TryParse(string? raw, [NotNullWhen(true)] out IRfidTagData? data, out string error);

    /// <summary>校验待写字段并按协议组装标签文本.</summary>
    /// <param name="data">当前协议支持的数据对象, 可由调用方新建或根据读卡结果生成.</param>
    /// <returns>供写卡操作使用的文本, 调用本方法不会访问设备.</returns>
    /// <exception cref="ArgumentException">数据类型或字段内容不符合当前协议.</exception>
    string Encode(IRfidTagData data);
}

/// <summary>
/// 保存标签原文, 并为不同协议提供统一的字段读取方式.
/// </summary>
/// <remarks>
/// 各协议自行定义字段名称和类型. 通用工站可按名称取值,
/// 熟悉具体协议的工站也可以直接访问对应结果类型的属性.
/// </remarks>
public interface IRfidTagData
{
    /// <summary>读卡原文, 用于追溯. 新建的待写数据可留空.</summary>
    string Raw { get; }

    /// <summary>按协议约定的字段名读取值, 保留原有类型.</summary>
    /// <typeparam name="T">调用方期望的字段类型.</typeparam>
    /// <param name="key">协议定义的字段名, 如 Tray 的 <c>BoardCode</c>.</param>
    /// <param name="value">读取成功时的字段值, 失败时为该类型的默认值.</param>
    /// <returns>字段存在且类型匹配时返回 <see langword="true"/>.</returns>
    bool TryGetValue<T>(string key, [MaybeNullWhen(false)] out T value);
}