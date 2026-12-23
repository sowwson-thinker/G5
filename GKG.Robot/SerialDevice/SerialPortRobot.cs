using RJCP.IO.Ports;
using System;
using System.IO;

namespace GKG.Robot
{
    /// <summary>
    /// 通用串口类：表示一个物理串口，保存完整 <see cref="SerialPortParameters"/>，负责串口的打开、关闭、原始字节读写和释放。
    /// <para>
    /// 默认使用 <see cref="SerialPortStream"/> 按全部串口参数操作物理端口，适用于不同串口设备；
    /// 类本身不包含任何具体设备协议。需要由专用驱动管理物理端口时，可继承本类并重写受保护的传输钩子。
    /// </para>
    /// <para>
    /// 构造时只校验并保存参数副本，不打开串口。是否以及何时调用 <see cref="Connect"/>、<see cref="Disconnect"/> 和
    /// <see cref="Dispose"/> 由持有实例的调用方决定。
    /// </para>
    /// </summary>
    public class SerialPortRobot : IDisposable
    {
        /// <summary>
        /// 保护连接状态和传输生命周期的同步锁。
        /// </summary>
        private readonly object syncRoot = new object();

        /// <summary>
        /// 串行化原始 I/O 调用；生命周期操作不等待此锁，以便断开或释放能关闭传输并打断阻塞读写。
        /// </summary>
        private readonly object ioRoot = new object();

        /// <summary>
        /// 创建时校验并保存的完整串口参数副本。
        /// </summary>
        private readonly SerialPortParameters serialPortParameters;

        /// <summary>
        /// 默认 RJCP 串口流；仅由通用默认传输实现使用。
        /// </summary>
        private volatile SerialPortStream? stream;

        /// <summary>
        /// 当前正在执行的原始传输调用数量；重连前等待旧传输调用退出，释放不受其限制。
        /// </summary>
        private int activeTransportCalls;

        /// <summary>
        /// 当前实例是否已释放。
        /// </summary>
        private bool disposed;

        /// <summary>
        /// 按完整串口参数创建通用串口实例。构造时只校验并保存参数副本，不打开物理串口。
        /// </summary>
        /// <param name="serialPortParameters">完整串口参数（串口名、波特率、帧格式、流控、信号线、超时和缓冲区）</param>
        /// <exception cref="ArgumentNullException"><paramref name="serialPortParameters"/> 为空时抛出。</exception>
        /// <exception cref="ArgumentException">串口参数不合法时抛出。</exception>
        public SerialPortRobot(SerialPortParameters serialPortParameters)
        {
            ArgumentNullException.ThrowIfNull(serialPortParameters);

            SerialPortParameters snapshot = serialPortParameters.Clone();
            snapshot.PortName = snapshot.PortName?.Trim() ?? string.Empty;
            snapshot.Validate();
            this.serialPortParameters = snapshot;
        }

        /// <summary>
        /// 当前串口参数的独立副本；修改返回对象不会影响本实例已绑定的参数。
        /// </summary>
        public SerialPortParameters Parameters => serialPortParameters.Clone();

        /// <summary>
        /// 当前绑定的串口是否已打开。
        /// </summary>
        public bool IsConnected
        {
            get
            {
                lock (syncRoot)
                {
                    return !disposed && IsTransportConnected();
                }
            }
        }

        /// <summary>
        /// 按完整串口参数打开物理串口。已连接时重复调用不执行任何操作。
        /// </summary>
        /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
        /// <exception cref="IOException">串口打开失败时抛出。</exception>
        public void Connect()
        {
            lock (syncRoot)
            {
                ThrowIfDisposed();
                if (IsTransportConnected())
                {
                    return;
                }

                while (!disposed && activeTransportCalls > 0)
                {
                    Monitor.Wait(syncRoot);
                }

                ThrowIfDisposed();
                ConnectTransport();
            }
        }

        /// <summary>
        /// 关闭物理串口但保留本实例，允许之后再次调用 <see cref="Connect"/>。
        /// 未连接或已释放时重复调用不执行任何操作。
        /// </summary>
        public void Disconnect()
        {
            lock (syncRoot)
            {
                if (disposed)
                {
                    return;
                }

                DisconnectTransport();
            }
        }

        /// <summary>
        /// 从已打开的串口读取原始字节。
        /// </summary>
        /// <param name="buffer">接收缓冲区</param>
        /// <param name="offset">写入接收缓冲区的起始索引</param>
        /// <param name="count">最多读取的字节数</param>
        /// <returns>实际读取的字节数</returns>
        /// <exception cref="ArgumentNullException"><paramref name="buffer"/> 为空时抛出。</exception>
        /// <exception cref="ArgumentOutOfRangeException">偏移量或读取数量为无效范围时抛出。</exception>
        /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
        /// <exception cref="InvalidOperationException">串口尚未连接时抛出。</exception>
        /// <exception cref="IOException">读取失败时抛出。</exception>
        public int Read(byte[] buffer, int offset, int count)
        {
            ArgumentNullException.ThrowIfNull(buffer);
            if (offset < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(offset), "读取缓冲区的起始索引不能小于 0。");
            }

            if (count < 0 || offset > buffer.Length - count)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "读取范围超出接收缓冲区。");
            }

            lock (ioRoot)
            {
                lock (syncRoot)
                {
                    ThrowIfDisposed();
                    if (count == 0)
                    {
                        return 0;
                    }

                    EnsureConnected();
                    activeTransportCalls++;
                }

                try
                {
                    return ReadTransport(buffer, offset, count);
                }
                finally
                {
                    CompleteTransportCall();
                }
            }
        }

        /// <summary>
        /// 向已打开的串口写入原始字节。
        /// </summary>
        /// <param name="data">待写入的原始字节</param>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> 为空时抛出。</exception>
        /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
        /// <exception cref="InvalidOperationException">串口尚未连接时抛出。</exception>
        /// <exception cref="IOException">写入失败时抛出。</exception>
        public void Write(byte[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            lock (ioRoot)
            {
                lock (syncRoot)
                {
                    ThrowIfDisposed();
                    if (data.Length == 0)
                    {
                        return;
                    }

                    EnsureConnected();
                    activeTransportCalls++;
                }

                try
                {
                    WriteTransport(data);
                }
                finally
                {
                    CompleteTransportCall();
                }
            }
        }

        /// <summary>
        /// 清空串口驱动的接收缓冲区。
        /// </summary>
        /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
        /// <exception cref="InvalidOperationException">串口尚未连接时抛出。</exception>
        public void DiscardInBuffer()
        {
            lock (ioRoot)
            {
                lock (syncRoot)
                {
                    ThrowIfDisposed();
                    EnsureConnected();
                    activeTransportCalls++;
                }

                try
                {
                    DiscardInBufferTransport();
                }
                finally
                {
                    CompleteTransportCall();
                }
            }
        }

        /// <summary>
        /// 清空串口驱动的发送缓冲区。
        /// </summary>
        /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
        /// <exception cref="InvalidOperationException">串口尚未连接时抛出。</exception>
        public void DiscardOutBuffer()
        {
            lock (ioRoot)
            {
                lock (syncRoot)
                {
                    ThrowIfDisposed();
                    EnsureConnected();
                    activeTransportCalls++;
                }

                try
                {
                    DiscardOutBufferTransport();
                }
                finally
                {
                    CompleteTransportCall();
                }
            }
        }

        /// <summary>
        /// 释放当前实例并关闭物理串口。重复调用安全，释放后不能再次连接或读写。
        /// </summary>
        public void Dispose()
        {
            lock (syncRoot)
            {
                if (disposed)
                {
                    return;
                }

                disposed = true;
                try
                {
                    DisposeTransport();
                }
                catch
                {
                    // 释放阶段尽最大可能关闭底层资源，不覆盖调用方已有异常。
                }

                Monitor.PulseAll(syncRoot);
            }

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 结束一次原始传输调用；若没有其他旧传输调用，则唤醒等待重连的线程。
        /// </summary>
        private void CompleteTransportCall()
        {
            lock (syncRoot)
            {
                activeTransportCalls--;
                if (activeTransportCalls == 0)
                {
                    Monitor.PulseAll(syncRoot);
                }
            }
        }

        /// <summary>
        /// 取得当前绑定参数的独立副本，供派生传输实现读取。
        /// </summary>
        protected SerialPortParameters GetParametersSnapshot()
        {
            return serialPortParameters.Clone();
        }

        /// <summary>
        /// 查询底层传输是否已连接。调用方持有 <see cref="syncRoot"/>。
        /// </summary>
        protected virtual bool IsTransportConnected()
        {
            SerialPortStream? currentStream = stream;
            return currentStream is not null && currentStream.IsOpen;
        }

        /// <summary>
        /// 建立底层传输连接。默认按完整串口参数配置并打开 <see cref="SerialPortStream"/>。
        /// </summary>
        /// <exception cref="IOException">串口打开失败时抛出。</exception>
        protected virtual void ConnectTransport()
        {
            // 清理可能已失效但尚未释放的旧传输，避免重连时丢失旧句柄。
            if (stream is not null)
            {
                DisconnectTransport();
            }

            SerialPortParameters parameters = serialPortParameters;
            SerialPortStream candidate = new SerialPortStream();
            try
            {
                candidate.PortName = parameters.PortName;
                candidate.BaudRate = parameters.BaudRate;
                candidate.DataBits = parameters.DataBits;
                candidate.StopBits = parameters.StopBits;
                candidate.Parity = parameters.Parity;
                candidate.Handshake = parameters.Handshake;
                candidate.DtrEnable = parameters.DtrEnable;
                candidate.RtsEnable = parameters.RtsEnable;
                candidate.ReadTimeout = parameters.ReadTimeout;
                candidate.WriteTimeout = parameters.WriteTimeout;
                candidate.ReadBufferSize = parameters.ReadBufferSize;
                candidate.WriteBufferSize = parameters.WriteBufferSize;
                candidate.Open();
                stream = candidate;
            }
            catch (Exception ex)
            {
                try
                {
                    candidate.Dispose();
                }
                catch
                {
                    // 打开失败时已尽力释放候选串口，保留原始失败原因。
                }

                throw new IOException($"打开串口 {parameters.PortName} 失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 关闭底层传输连接但允许之后重新连接。
        /// </summary>
        protected virtual void DisconnectTransport()
        {
            SerialPortStream? currentStream = stream;
            stream = null;
            if (currentStream is null)
            {
                return;
            }

            try
            {
                if (currentStream.IsOpen)
                {
                    currentStream.Close();
                }
            }
            catch
            {
                // 连接状态已清除，关闭旧串口时的异常不再向外传播。
            }
            finally
            {
                try
                {
                    currentStream.Dispose();
                }
                catch
                {
                    // 释放旧串口时的异常不再向外传播。
                }
            }
        }

        /// <summary>
        /// 释放底层传输资源。默认关闭并释放当前串口，派生实现可释放自身传输。
        /// </summary>
        protected virtual void DisposeTransport()
        {
            DisconnectTransport();
        }

        /// <summary>
        /// 从底层传输读取原始字节，调用方已确保传输已连接。
        /// </summary>
        /// <param name="buffer">接收缓冲区</param>
        /// <param name="offset">写入接收缓冲区的起始索引</param>
        /// <param name="count">最多读取的字节数</param>
        /// <returns>实际读取的字节数</returns>
        protected virtual int ReadTransport(byte[] buffer, int offset, int count)
        {
            SerialPortStream currentStream = stream
                ?? throw new InvalidOperationException("串口尚未连接，请先调用 Connect()。");
            return currentStream.Read(buffer, offset, count);
        }

        /// <summary>
        /// 向底层传输写入原始字节，调用方已确保传输已连接。
        /// </summary>
        /// <param name="data">待写入的原始字节</param>
        protected virtual void WriteTransport(byte[] data)
        {
            SerialPortStream currentStream = stream
                ?? throw new InvalidOperationException("串口尚未连接，请先调用 Connect()。");
            currentStream.Write(data, 0, data.Length);
        }

        /// <summary>
        /// 清空底层传输的接收缓冲区。
        /// </summary>
        protected virtual void DiscardInBufferTransport()
        {
            SerialPortStream currentStream = stream
                ?? throw new InvalidOperationException("串口尚未连接，请先调用 Connect()。");
            currentStream.DiscardInBuffer();
        }

        /// <summary>
        /// 清空底层传输的发送缓冲区。
        /// </summary>
        protected virtual void DiscardOutBufferTransport()
        {
            SerialPortStream currentStream = stream
                ?? throw new InvalidOperationException("串口尚未连接，请先调用 Connect()。");
            currentStream.DiscardOutBuffer();
        }

        /// <summary>
        /// 确认当前实例尚未释放，调用方持有同步锁。
        /// </summary>
        /// <exception cref="ObjectDisposedException">当前实例已释放时抛出。</exception>
        protected void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(disposed, this);
        }

        /// <summary>
        /// 确认底层传输已连接，调用方持有同步锁。
        /// </summary>
        /// <exception cref="InvalidOperationException">串口尚未连接时抛出。</exception>
        private void EnsureConnected()
        {
            if (!IsTransportConnected())
            {
                throw new InvalidOperationException($"串口 {serialPortParameters.PortName} 尚未连接，请先调用 Connect()。");
            }
        }
    }
}
