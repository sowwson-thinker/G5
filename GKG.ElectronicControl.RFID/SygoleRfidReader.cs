// 本文件将思古 HF Modbus SDK 封装为基础库 RFID 读写器实现。

using Sygole.HFModbus;

namespace GKG.ElectronicControl.RFID;

/// <summary>基于思古 HF Modbus SDK 的 RFID 读写器驱动封装。</summary>
/// <remarks>
/// 此类只负责串口连接、版本查询及标签寄存器原始读写；固定标签区域、文本编码和功能头状态由上层实现。
/// 同一实例的 SDK 调用会串行执行，避免并发访问同一串口。
/// 请求超过单次寄存器上限时, 驱动沿连续地址分批传输. 写入中断时, 已完成的批次仍保留在标签中.
/// </remarks>
public sealed class SygoleRfidReader : IRfidReader
{
    /// <summary>思古 SDK 单次读写请求允许处理的最大寄存器数量。</summary>
    private const int MaxRegistersPerRequest = 120;

    /// <summary>一个 16 位标签寄存器所占用的字节数。</summary>
    private const int BytesPerRegister = 2;

    /// <summary>当前读头实例使用的串口连接参数副本。</summary>
    private readonly SygoleRfidConnectionOptions _options;

    /// <summary>保护 SDK 主站及其连接状态的同步锁。</summary>
    private readonly object _syncRoot = new();

    /// <summary>当前已打开的思古 SDK 主站；未连接时为 <see langword="null"/>。</summary>
    private ModbusAPI? _readerApi;

    /// <summary>指示当前实例是否已释放；释放后不能再次连接或读写。</summary>
    private bool _disposed;

    /// <summary>创建思古 HF Modbus RFID 读头驱动实例。</summary>
    /// <param name="options">串口名称、波特率和用于连接检测的设备地址。</param>
    /// <exception cref="ArgumentNullException">连接参数为空时抛出。</exception>
    /// <exception cref="ArgumentException">串口名称为空白时抛出。</exception>
    /// <exception cref="ArgumentOutOfRangeException">波特率不大于 0 时抛出。</exception>
    public SygoleRfidReader(SygoleRfidConnectionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.PortName))
        {
            throw new ArgumentException("串口名称不能为空。", nameof(options));
        }

        if (options.BaudRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "波特率必须大于 0。");
        }

        _options = options with { PortName = options.PortName.Trim() };
    }

    /// <summary>指示此实例当前是否持有已打开的思古 SDK 主站。</summary>
    /// <remarks>该属性反映本实例的连接状态，不主动探测读头是否仍在线。</remarks>
    public bool IsConnected
    {
        get
        {
            lock (_syncRoot)
            {
                return _readerApi is not null;
            }
        }
    }

    /// <summary>打开配置的串口，并通过查询读头版本确认设备可通信。</summary>
    /// <remarks>重复调用时会先关闭当前连接，再重新建立连接。</remarks>
    /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
    /// <exception cref="IOException">串口无法打开、读头无响应或连接初始化失败时抛出。</exception>
    public void Connect()
    {
        lock (_syncRoot)
        {
            ThrowIfDisposed();
            DisconnectUnsafe();

            // 待验证的主站, 确认读头响应后才将它保存为当前连接.
            ModbusAPI? candidate = null;
            try
            {
                candidate = new ModbusAPI();
                if (!candidate.CreateMast(_options.PortName, _options.BaudRate))
                {
                    throw new IOException($"打开思古 RFID 读头串口 {_options.PortName} 失败。");
                }

                // 连接探测时由 SDK 填充的固件版本缓冲区.
                byte[] firmwareVersion = new byte[4];
                // 同次探测返回的硬件版本缓冲区.
                byte[] hardwareVersion = new byte[4];
                // 查询状态用于判断指定设备地址的读头是否响应.
                Status_Enum status = candidate.GetVersion(
                    _options.DeviceAddress,
                    ref firmwareVersion,
                    ref hardwareVersion);
                if (status != Status_Enum.Succeed)
                {
                    throw new IOException(
                        $"串口已打开，但思古 RFID 读头未响应，设备地址={_options.DeviceAddress}，状态={status}。");
                }

                _readerApi = candidate;
                candidate = null;
            }
            catch (Exception ex)
            {
                // 保留连接失败的原始异常, 关闭尚未交给实例管理的主站.
                TryCloseMaster(candidate);
                if (ex is IOException)
                {
                    throw;
                }

                throw new IOException(
                    $"连接思古 RFID 读头失败，串口={_options.PortName}，波特率={_options.BaudRate}。",
                    ex);
            }
        }
    }

    /// <summary>关闭当前思古 SDK 主站并断开串口连接。</summary>
    /// <remarks>调用后仍可再次调用 <see cref="Connect"/>；重复调用或释放后调用均安全。</remarks>
    public void Disconnect()
    {
        lock (_syncRoot)
        {
            if (_disposed)
            {
                return;
            }

            DisconnectUnsafe();
        }
    }

    /// <summary>查询指定设备地址的读头软、硬件版本。</summary>
    /// <param name="deviceId">读头在通信链路上的设备地址。</param>
    /// <returns>读头返回的软、硬件版本原始字节。</returns>
    /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
    /// <exception cref="InvalidOperationException">当前实例尚未连接时抛出。</exception>
    /// <exception cref="IOException">版本查询期间发生通信异常或读头返回失败状态时抛出。</exception>
    public RfidReaderVersion GetVersion(byte deviceId)
    {
        lock (_syncRoot)
        {
            // 本次查询使用的已连接主站.
            ModbusAPI api = GetConnectedApi();
            // SDK 返回的固件版本原始字节.
            byte[] firmwareVersion = new byte[4];
            // SDK 返回的硬件版本原始字节.
            byte[] hardwareVersion = new byte[4];

            // 版本查询结果, 用于判断通信端口是否已经关闭.
            Status_Enum status;
            try
            {
                status = api.GetVersion(deviceId, ref firmwareVersion, ref hardwareVersion);
            }
            catch (Exception ex)
            {
                // 查询抛出异常时废弃当前连接, 保留底层错误供调用方排查.
                InvalidateConnectionUnsafe();
                throw new IOException($"查询思古 RFID 读头版本失败，设备地址={deviceId}。", ex);
            }

            if (status != Status_Enum.Succeed)
            {
                InvalidateIfCommunicationClosed(status);
                throw new IOException($"思古 RFID 读头版本查询失败，设备地址={deviceId}，状态={status}。");
            }

            return new RfidReaderVersion(firmwareVersion, hardwareVersion);
        }
    }

    /// <summary>从标签内存读取连续的 16 位寄存器，并返回原始字节。</summary>
    /// <param name="deviceId">读头在通信链路上的设备地址。</param>
    /// <param name="startRegisterAddress">标签内存起始寄存器地址，不是字节偏移。</param>
    /// <param name="registerCount">要读取的寄存器数量，必须大于 0。</param>
    /// <returns>按读头返回顺序排列的数据，长度为寄存器数量的两倍。</returns>
    /// <remarks>请求超过 SDK 单次上限时会自动分批；任何一批失败都会抛出异常，不返回部分数据。</remarks>
    /// <exception cref="ArgumentOutOfRangeException">寄存器数量为 0 或地址区间超出 16 位范围时抛出。</exception>
    /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
    /// <exception cref="InvalidOperationException">当前实例尚未连接时抛出。</exception>
    /// <exception cref="IOException">读写器通信失败或 SDK 返回数据长度异常时抛出。</exception>
    public byte[] ReadTagMemory(byte deviceId, ushort startRegisterAddress, ushort registerCount)
    {
        ValidateRegisterRange(startRegisterAddress, registerCount);

        lock (_syncRoot)
        {
            // 各读取批次共用的主站.
            ModbusAPI api = GetConnectedApi();
            // 按寄存器地址顺序拼接各批次数据的完整缓冲区.
            byte[] result = new byte[registerCount * BytesPerRegister];
            // 已读取的字节数, 同时是下一批在结果缓冲区中的起始偏移.
            int completedBytes = 0;

            while (completedBytes < result.Length)
            {
                // 将已读字节数换算成寄存器偏移, 得到本批起始地址.
                ushort address = (ushort)(startRegisterAddress + completedBytes / BytesPerRegister);
                // 本批向 SDK 请求的寄存器数量.
                ushort batchRegisterCount = GetBatchRegisterCount(registerCount, completedBytes);
                // 预期返回的字节数, 用于识别不完整的读取结果.
                int batchByteCount = batchRegisterCount * BytesPerRegister;
                // 由 SDK 返回的本批原始数据.
                byte[]? batch = null;

                // 本批读取状态, 需同时检查返回数据长度.
                Status_Enum status;
                try
                {
                    status = api.ReadTagMemory(deviceId, address, batchRegisterCount, ref batch);
                }
                catch (Exception ex)
                {
                    // 附上失败批次的寄存器地址, 保留 SDK 异常作为内部异常.
                    InvalidateConnectionUnsafe();
                    throw new IOException(
                        $"读取思古 RFID 标签内存失败，设备地址={deviceId}，寄存器地址={address}。",
                        ex);
                }

                if (status != Status_Enum.Succeed || batch is null || batch.Length != batchByteCount)
                {
                    InvalidateIfCommunicationClosed(status);
                    throw new IOException(
                        $"读取思古 RFID 标签内存失败，设备地址={deviceId}，寄存器地址={address}，" +
                        $"寄存器数量={batchRegisterCount}，状态={status}，返回字节数={batch?.Length ?? 0}，" +
                        $"预期字节数={batchByteCount}。");
                }

                Array.Copy(batch, 0, result, completedBytes, batchByteCount);
                completedBytes += batchByteCount;
            }

            return result;
        }
    }

    /// <summary>从指定标签寄存器地址开始写入原始字节。</summary>
    /// <param name="deviceId">读头在通信链路上的设备地址。</param>
    /// <param name="startRegisterAddress">标签内存起始寄存器地址，不是字节偏移。</param>
    /// <param name="registerCount">要写入的寄存器数量，必须大于 0。</param>
    /// <param name="data">待写入的原始字节，长度必须等于寄存器数量的两倍。</param>
    /// <remarks>请求超过 SDK 单次上限时会自动分批；失败时之前已成功写入的批次不会自动回滚。</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> 为空时抛出。</exception>
    /// <exception cref="ArgumentOutOfRangeException">寄存器数量为 0 或地址区间超出 16 位范围时抛出。</exception>
    /// <exception cref="ArgumentException">数据字节数与寄存器数量不匹配时抛出。</exception>
    /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
    /// <exception cref="InvalidOperationException">当前实例尚未连接时抛出。</exception>
    /// <exception cref="IOException">写入期间发生通信异常或读头返回失败状态时抛出；失败时标签可能已被部分写入。</exception>
    public void WriteTagMemory(byte deviceId, ushort startRegisterAddress, ushort registerCount, byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ValidateRegisterRange(startRegisterAddress, registerCount);

        // 整个目标寄存器区间对应的字节数, 在写入首批之前校验.
        int expectedByteCount = registerCount * BytesPerRegister;
        if (data.Length != expectedByteCount)
        {
            throw new ArgumentException(
                $"写入数据长度必须为 {expectedByteCount} 字节，实际为 {data.Length} 字节。",
                nameof(data));
        }

        lock (_syncRoot)
        {
            // 各写入批次共用的主站.
            ModbusAPI api = GetConnectedApi();
            // 已确认写入的字节数, 失败时不计入状态未知的当前批次.
            int completedBytes = 0;

            while (completedBytes < data.Length)
            {
                // 本批写入的起始寄存器地址.
                ushort address = (ushort)(startRegisterAddress + completedBytes / BytesPerRegister);
                // 受 SDK 单次请求上限约束的寄存器数量.
                ushort batchRegisterCount = GetBatchRegisterCount(registerCount, completedBytes);
                // 从输入数组中复制到本批缓冲区的字节数.
                int batchByteCount = batchRegisterCount * BytesPerRegister;
                // 仅包含本次 SDK 请求要写入的连续数据.
                byte[] batch = new byte[batchByteCount];
                Array.Copy(data, completedBytes, batch, 0, batchByteCount);

                // 本批写入状态, 成功后才能推进已确认的字节数.
                Status_Enum status;
                try
                {
                    status = api.WriteTagMemory(deviceId, address, batchRegisterCount, batch);
                }
                catch (Exception ex)
                {
                    // 保留 SDK 异常并记录写入进度, 便于确认可能受影响的标签区域.
                    InvalidateConnectionUnsafe();
                    throw new IOException(
                        $"写入思古 RFID 标签内存时发生通信异常，设备地址={deviceId}，寄存器地址={address}，" +
                        $"已确认写入={completedBytes} 字节；标签可能已被部分写入。",
                        ex);
                }

                if (status != Status_Enum.Succeed)
                {
                    InvalidateIfCommunicationClosed(status);
                    throw new IOException(
                        $"写入思古 RFID 标签内存失败，设备地址={deviceId}，寄存器地址={address}，" +
                        $"已确认写入={completedBytes} 字节，状态={status}；标签可能已被部分写入。");
                }

                completedBytes += batchByteCount;
            }
        }
    }

    /// <summary>释放 SDK 主站并标记当前实例不可再次使用。</summary>
    public void Dispose()
    {
        lock (_syncRoot)
        {
            if (_disposed)
            {
                return;
            }

            DisconnectUnsafe();
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>获取已连接的 SDK 主站。</summary>
    /// <returns>当前已连接的思古 SDK 主站。</returns>
    /// <remarks>调用此方法的代码必须已持有 <see cref="_syncRoot"/>。</remarks>
    /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
    /// <exception cref="InvalidOperationException">当前实例尚未连接时抛出。</exception>
    private ModbusAPI GetConnectedApi()
    {
        ThrowIfDisposed();
        return _readerApi ?? throw new InvalidOperationException("思古 RFID 读头尚未连接，请先调用 Connect()。");
    }

    /// <summary>验证寄存器数量和起始地址构成的地址区间有效。</summary>
    /// <param name="startRegisterAddress">起始寄存器地址。</param>
    /// <param name="registerCount">连续寄存器数量。</param>
    /// <exception cref="ArgumentOutOfRangeException">数量为 0 或地址区间超出 16 位范围时抛出。</exception>
    private static void ValidateRegisterRange(ushort startRegisterAddress, ushort registerCount)
    {
        if (registerCount == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(registerCount), "寄存器数量必须大于 0。");
        }

        if ((uint)startRegisterAddress + registerCount > (uint)ushort.MaxValue + 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(registerCount),
                "起始寄存器地址和寄存器数量超出 16 位寄存器地址范围。");
        }
    }

    /// <summary>根据单次请求上限计算本批次应处理的寄存器数量。</summary>
    /// <param name="totalRegisterCount">本次操作的寄存器总数。</param>
    /// <param name="completedBytes">此前已完成处理的字节数。</param>
    /// <returns>当前批次的寄存器数量。</returns>
    private static ushort GetBatchRegisterCount(ushort totalRegisterCount, int completedBytes)
    {
        // 剩余工作量以寄存器为单位, 可直接与单次请求上限比较.
        int remaining = totalRegisterCount - completedBytes / BytesPerRegister;
        return (ushort)Math.Min(remaining, MaxRegistersPerRequest);
    }

    /// <summary>当 SDK 报告通信端口已关闭时清除当前连接状态。</summary>
    /// <param name="status">思古 SDK 返回的操作状态。</param>
    /// <remarks>其他失败状态由调用方转换为对应操作异常。</remarks>
    private void InvalidateIfCommunicationClosed(Status_Enum status)
    {
        if (status == Status_Enum.CommClose)
        {
            InvalidateConnectionUnsafe();
        }
    }

    /// <summary>从实例中移除当前主站并尝试释放其串口资源。</summary>
    /// <remarks>先清除实例引用，确保主站释放失败时实例也不会继续使用该主站。</remarks>
    private void InvalidateConnectionUnsafe()
    {
        // 暂存待关闭的主站, 使实例能在释放串口之前先清除连接状态.
        ModbusAPI? api = _readerApi;
        _readerApi = null;
        TryCloseMaster(api);
    }

    /// <summary>执行断开连接操作。</summary>
    /// <remarks>调用此方法的代码必须已持有 <see cref="_syncRoot"/>；之后仍可重新连接。</remarks>
    private void DisconnectUnsafe()
    {
        InvalidateConnectionUnsafe();
    }

    /// <summary>尝试关闭指定的思古 SDK 主站。</summary>
    /// <param name="api">待关闭的主站；为空时不执行操作。</param>
    /// <remarks>忽略 SDK 释放资源时产生的异常，以免覆盖原始通信错误。</remarks>
    private static void TryCloseMaster(ModbusAPI? api)
    {
        try
        {
            api?.DelMast();
        }
        catch
        {
            // 释放失败时仍清除本实例的引用，避免继续使用可能失效的主站。
        }
    }

    /// <summary>确保当前实例尚未释放。</summary>
    /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
