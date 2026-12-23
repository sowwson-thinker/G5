using RJCP.IO.Ports;
using System;
using SerialHandshake = RJCP.IO.Ports.Handshake;
using SerialParity = RJCP.IO.Ports.Parity;
using SerialStopBits = RJCP.IO.Ports.StopBits;

namespace GKG.Robot
{
    /// <summary>
    /// 通用串口连接参数，描述一个物理串口及完整的帧格式、流控和超时设置。
    /// 由调用方传给电气管理创建对应的串口类，串口类按需用于打开物理串口。
    /// 默认值为 115200 波特、8 数据位、无校验、1 个停止位、无流控、DTR/RTS 关闭、读写超时 1000 ms、缓冲区 4096 字节。
    /// </summary>
    public class SerialPortParameters
    {
        /// <summary>
        /// <see cref="ReadTimeout"/> 和 <see cref="WriteTimeout"/> 使用的无限等待值。
        /// </summary>
        public const int InfiniteTimeout = -1;

        /// <summary>
        /// 电脑上连接设备的串口名称，例如 COM3。
        /// </summary>
        public string PortName { get; set; } = string.Empty;

        /// <summary>
        /// 串口波特率，单位为 Baud，必须大于 0 且与设备设置一致。
        /// </summary>
        public int BaudRate { get; set; } = 115200;

        /// <summary>
        /// 每个字符的数据位数，标准串口支持 5、6、7、8 位。
        /// </summary>
        public int DataBits { get; set; } = 8;

        /// <summary>
        /// 停止位数量。
        /// </summary>
        public SerialStopBits StopBits { get; set; } = SerialStopBits.One;

        /// <summary>
        /// 奇偶校验方式。
        /// </summary>
        public SerialParity Parity { get; set; } = SerialParity.None;

        /// <summary>
        /// 流控/握手方式：None、XOn、Rts、Dtr、RtsXOn、DtrXOn、DtrRts、DtrRtsXOn。
        /// </summary>
        public SerialHandshake Handshake { get; set; } = SerialHandshake.None;

        /// <summary>
        /// 是否启用数据终端就绪（DTR）信号线。
        /// </summary>
        public bool DtrEnable { get; set; }

        /// <summary>
        /// 是否启用请求发送（RTS）信号线。
        /// </summary>
        public bool RtsEnable { get; set; }

        /// <summary>
        /// 读取超时时间，单位为毫秒；0 表示不等待，<see cref="InfiniteTimeout"/> 表示无限等待。
        /// </summary>
        public int ReadTimeout { get; set; } = 1000;

        /// <summary>
        /// 写入超时时间，单位为毫秒；0 表示不等待，<see cref="InfiniteTimeout"/> 表示无限等待。
        /// </summary>
        public int WriteTimeout { get; set; } = 1000;

        /// <summary>
        /// 串口驱动读缓冲区大小，单位为字节，必须大于 0。
        /// </summary>
        public int ReadBufferSize { get; set; } = 4096;

        /// <summary>
        /// 串口驱动写缓冲区大小，单位为字节，必须大于 0。
        /// </summary>
        public int WriteBufferSize { get; set; } = 4096;

        /// <summary>
        /// 校验完整串口参数。
        /// </summary>
        /// <exception cref="ArgumentException">串口名称为空白、波特率或缓冲区大小不大于 0、数据位数不在 5~8、枚举值未定义或超时小于 -1 时抛出。</exception>
        public virtual void Validate()
        {
            if (string.IsNullOrWhiteSpace(PortName))
            {
                throw new ArgumentException("串口名称不能为空。", nameof(PortName));
            }

            if (BaudRate <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(BaudRate), "串口波特率必须大于 0。");
            }

            if (DataBits < 5 || DataBits > 8)
            {
                throw new ArgumentOutOfRangeException(nameof(DataBits), "串口数据位数必须为 5、6、7 或 8。");
            }

            if (!Enum.IsDefined(StopBits))
            {
                throw new ArgumentOutOfRangeException(nameof(StopBits), "串口停止位参数无效。");
            }

            if (!Enum.IsDefined(Parity))
            {
                throw new ArgumentOutOfRangeException(nameof(Parity), "串口校验方式参数无效。");
            }

            if (!Enum.IsDefined(Handshake))
            {
                throw new ArgumentOutOfRangeException(nameof(Handshake), "串口流控方式参数无效。");
            }

            if (ReadTimeout < InfiniteTimeout)
            {
                throw new ArgumentOutOfRangeException(nameof(ReadTimeout), "串口读取超时不能小于 -1。");
            }

            if (WriteTimeout < InfiniteTimeout)
            {
                throw new ArgumentOutOfRangeException(nameof(WriteTimeout), "串口写入超时不能小于 -1。");
            }

            if (ReadBufferSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ReadBufferSize), "串口读缓冲区大小必须大于 0。");
            }

            if (WriteBufferSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(WriteBufferSize), "串口写缓冲区大小必须大于 0。");
            }
        }

        /// <summary>
        /// 复制当前串口参数，得到字段完全相同且互不共享可变状态的新实例。
        /// </summary>
        public virtual SerialPortParameters Clone()
        {
            // 保留运行时派生类型及其专有字段，避免基类构造或请求快照时被切片；含可变引用字段的派生类应重写深拷贝。
            return (SerialPortParameters)MemberwiseClone();
        }
    }
}
