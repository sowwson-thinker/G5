using GKG.ElectronicControl.RFID;

namespace GKG.Robot
{
    /// <summary>
    /// RFID 读头会话：绑定一个固定串口，为 RFID 读头设备、控制指令和连接探测提供同一个读头实例。
    /// 已建立的连接会被复用；连接失效或读写异常后释放旧连接，下次访问时按绑定串口重新连接。
    /// 同一会话上的读头操作串行执行。
    /// </summary>
    internal sealed class RFIDReaderSession : IDisposable
    {
        /// <summary>
        /// 保护读头实例的同步锁
        /// </summary>
        private readonly object _syncRoot = new object();

        /// <summary>
    /// 创建会话时绑定并做副本保存的完整串口参数
        /// </summary>
        private readonly SerialPortParameters _serialPortParameters;

        /// <summary>
        /// 当前持有的读头实例；未连接时为 null
        /// </summary>
        private IRfidReader? _reader;

        /// <summary>
        /// 会话是否已释放
        /// </summary>
        private bool _disposed;

        /// <summary>
        /// 创建绑定指定串口的 RFID 读头会话。
        /// </summary>
        /// <param name="serialPortParameters">通用串口参数；会话保存完整参数副本，外部后续修改不影响已绑定串口</param>
        public RFIDReaderSession(SerialPortParameters serialPortParameters)
        {
            ArgumentNullException.ThrowIfNull(serialPortParameters);
            _serialPortParameters = serialPortParameters.Clone();
            _serialPortParameters.PortName = _serialPortParameters.PortName?.Trim() ?? string.Empty;
            _serialPortParameters.Validate();
        }

        /// <summary>
        /// 当前是否持有已打开的思古 SDK 连接。
        /// </summary>
        public bool IsConnected
        {
            get
            {
                lock (_syncRoot)
                {
                    return !_disposed && _reader is not null && _reader.IsConnected;
                }
            }
        }

        /// <summary>
        /// 按绑定串口参数和 RFID 配置中的设备地址打开思古 SDK 连接, 并查询版本确认读头在线.
        /// 已连接时直接复用, 后续主动探测由 <see cref="TestConnection"/> 完成.
        /// </summary>
        public void Connect()
        {
            lock (_syncRoot)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                EnsureConnectedUnsafe(null);
            }
        }

        /// <summary>
        /// 关闭当前思古 SDK 连接并清除旧主站，保留会话供之后重新连接。
        /// </summary>
        public void Disconnect()
        {
            lock (_syncRoot)
            {
                if (_disposed)
                {
                    return;
                }

                DisposeReaderUnsafe();
            }
        }

        /// <summary>
        /// 从标签内存读取连续的 16 位寄存器，返回原始字节。
        /// </summary>
        /// <param name="deviceAddress">读头设备地址</param>
        /// <param name="startRegisterAddress">起始寄存器地址（不是字节偏移）</param>
        /// <param name="registerCount">读取的寄存器数量；超过单次驱动传输上限时由会话分批读取</param>
        /// <returns>按读头返回顺序排列的原始字节，长度为寄存器数量的两倍</returns>
        public byte[] Read(byte deviceAddress, ushort startRegisterAddress, int registerCount)
        {
            ValidateRegisterRange(startRegisterAddress, registerCount);

            lock (_syncRoot)
            {
                IRfidReader reader = EnsureConnectedUnsafe(deviceAddress);
                try
                {
                    byte[] result = new byte[registerCount * 2];
                    int completedRegisters = 0;
                    while (completedRegisters < registerCount)
                    {
                        ushort batchRegisterCount = (ushort)Math.Min(registerCount - completedRegisters, ushort.MaxValue);
                        ushort batchAddress = (ushort)(startRegisterAddress + completedRegisters);
                        byte[] batch = reader.ReadTagMemory(deviceAddress, batchAddress, batchRegisterCount);
                        Array.Copy(batch, 0, result, completedRegisters * 2, batch.Length);
                        completedRegisters += batchRegisterCount;
                    }

                    return result;
                }
                catch
                {
                    // 读写异常后丢弃当前连接，下次访问重新连接，避免复用已失效的主站或串口。
                    DisposeReaderUnsafe();
                    throw;
                }
            }
        }

        /// <summary>
        /// 从指定寄存器地址开始写入标签内存。
        /// </summary>
        /// <param name="deviceAddress">读头设备地址</param>
        /// <param name="startRegisterAddress">起始寄存器地址（不是字节偏移）</param>
        /// <param name="registerCount">写入的寄存器数量；超过单次驱动传输上限时由会话分批写入</param>
        /// <param name="data">待写入的原始字节，长度必须等于寄存器数量的两倍</param>
        public void Write(byte deviceAddress, ushort startRegisterAddress, int registerCount, byte[] data)
        {
            ValidateRegisterRange(startRegisterAddress, registerCount);
            if (data is null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            int expectedByteCount = registerCount * 2;
            if (data.Length != expectedByteCount)
            {
                throw new ArgumentException($"写入数据长度必须为 {expectedByteCount} 字节，实际为 {data.Length} 字节。", nameof(data));
            }

            lock (_syncRoot)
            {
                IRfidReader reader = EnsureConnectedUnsafe(deviceAddress);
                try
                {
                    int completedRegisters = 0;
                    while (completedRegisters < registerCount)
                    {
                        ushort batchRegisterCount = (ushort)Math.Min(registerCount - completedRegisters, ushort.MaxValue);
                        ushort batchAddress = (ushort)(startRegisterAddress + completedRegisters);
                        int batchByteCount = batchRegisterCount * 2;
                        byte[] batch = new byte[batchByteCount];
                        Array.Copy(data, completedRegisters * 2, batch, 0, batchByteCount);
                        reader.WriteTagMemory(deviceAddress, batchAddress, batchRegisterCount, batch);
                        completedRegisters += batchRegisterCount;
                    }
                }
                catch
                {
                    // 写入失败时标签可能已被部分写入，同时当前连接也不再可信，丢弃后由下次访问重建。
                    DisposeReaderUnsafe();
                    throw;
                }
            }
        }

        /// <summary>
        /// 按绑定的串口参数探测指定地址的读头是否在线。已有连接会先查询读头版本，
        /// 探测失败时丢弃旧连接并尝试重连。
        /// </summary>
        /// <param name="deviceAddress">读头设备地址</param>
        /// <param name="errorMessage">探测失败时的原因；成功时为空字符串</param>
        /// <returns>读头可正常通信返回 true，否则返回 false</returns>
        public bool TestConnection(byte deviceAddress, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                lock (_syncRoot)
                {
                    ObjectDisposedException.ThrowIf(_disposed, this);
                    if (_reader is not null && _reader.IsConnected)
                    {
                        try
                        {
                            _reader.GetVersion(deviceAddress);
                            return true;
                        }
                        catch
                        {
                            // 旧连接探测失败，丢弃后按同一参数重新连接确认。
                            DisposeReaderUnsafe();
                        }
                    }

                    EnsureConnectedUnsafe(deviceAddress);
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 释放当前读头实例及其串口资源；重复调用是安全的。
        /// </summary>
        public void Dispose()
        {
            lock (_syncRoot)
            {
                if (_disposed)
                {
                    return;
                }

                DisposeReaderUnsafe();
                _disposed = true;
            }
        }

        /// <summary>
        /// 校验寄存器起始地址和数量构成的区间有效。
        /// </summary>
        private static void ValidateRegisterRange(ushort startRegisterAddress, int registerCount)
        {
            if (registerCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(registerCount), "RFID 寄存器数量必须大于 0。");
            }

            if ((long)startRegisterAddress + registerCount > (long)ushort.MaxValue + 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(registerCount),
                    "RFID 起始寄存器地址和寄存器数量超出 16 位寄存器地址范围。");
            }
        }

        /// <summary>
        /// 取得已连接的读头；连接不存在或已失效时按绑定串口重新建立连接。
        /// 调用方必须持有 <see cref="_syncRoot"/>。
        /// </summary>
        private IRfidReader EnsureConnectedUnsafe(byte? deviceAddress)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_reader is not null && _reader.IsConnected)
            {
                return _reader;
            }

            DisposeReaderUnsafe();
            // 优先使用本次指令的设备地址, 单独连接时使用绑定的 RFID 配置, 避免使用猜测的默认地址.
            byte connectionAddress = deviceAddress
                ?? (_serialPortParameters as RFIDReaderParameters)?.DeviceAddress
                ?? throw new InvalidOperationException("RFID 连接缺少设备地址, 请提供 RFIDReaderParameters 或通过带设备地址的指令连接.");
            SygoleRfidConnectionOptions options = new SygoleRfidConnectionOptions(
                _serialPortParameters.PortName,
                _serialPortParameters.BaudRate,
                connectionAddress);
            var candidate = new SygoleRfidReader(options);
            try
            {
                candidate.Connect();
                _reader = candidate;
                return candidate;
            }
            catch
            {
                candidate.Dispose();
                throw;
            }
        }

        /// <summary>
        /// 释放当前读头实例；调用方必须持有 <see cref="_syncRoot"/>。
        /// </summary>
        private void DisposeReaderUnsafe()
        {
            IRfidReader? reader = _reader;
            _reader = null;
            if (reader is null)
            {
                return;
            }

            try
            {
                reader.Dispose();
            }
            catch
            {
                // 释放失败时仍清空引用，避免继续使用已失效的读头。
            }
        }
    }
}
