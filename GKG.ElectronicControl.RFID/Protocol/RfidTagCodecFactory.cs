using GKG.ElectronicControl.RFID.Protocol.Tray;

namespace GKG.ElectronicControl.RFID.Protocol;

/// <summary>协议的稳定标识、显示名称和说明. 调用方只需保存 Id.</summary>
public sealed record RfidProtocolInfo(string Id, string Name, string Description);

/// <summary>按协议 ID 创建编解码器. 每个工厂独立注册, 默认提供 GKG 料盘协议 V1.</summary>
public sealed class RfidTagCodecFactory
{
    private readonly Dictionary<string, (RfidProtocolInfo Info, Func<IRfidTagCodec> Create)> _protocols
        = new(StringComparer.Ordinal);

    public RfidTagCodecFactory()
    {
        Register(GkgTrayV1Codec.Info, static () => new GkgTrayV1Codec());
    }

    /// <summary>在使用工厂前注册协议. ID 区分大小写, 不允许重复.</summary>
    public void Register(RfidProtocolInfo info, Func<IRfidTagCodec> creator)
    {
        ArgumentNullException.ThrowIfNull(info);
        ArgumentException.ThrowIfNullOrWhiteSpace(info.Id);
        ArgumentException.ThrowIfNullOrWhiteSpace(info.Name);
        ArgumentNullException.ThrowIfNull(creator);
        if (!_protocols.TryAdd(info.Id, (info, creator)))
            throw new ArgumentException($"RFID 协议 {info.Id} 已注册.", nameof(info));
    }

    /// <summary>返回当前已注册的协议信息快照, 不创建编解码器.</summary>
    public IReadOnlyList<RfidProtocolInfo> GetProtocols() =>
        _protocols.Values.Select(entry => entry.Info).ToArray();

    /// <summary>根据已注册的协议 ID 创建编解码器, 未知协议不会回退到默认协议.</summary>
    public IRfidTagCodec Create(string protocolId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(protocolId);
        if (!_protocols.TryGetValue(protocolId, out var entry))
            throw new ArgumentException($"未注册的 RFID 协议 {protocolId}.", nameof(protocolId));

        var codec = entry.Create();
        if (codec?.ProtocolId != protocolId)
            throw new InvalidOperationException($"RFID 协议 {protocolId} 与注册 ID 不一致.");
        return codec;
    }
}