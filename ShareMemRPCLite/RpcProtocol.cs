using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Text;
using Newtonsoft.Json;

namespace ShareMemRPCLite
{
    public static class RpcProtocol
    {
        public const uint CommandMagic = 0x32525647; // GVR2
        public const uint ImageMagic = 0x32495647;   // GVI2
        public const ushort ProtocolVersion = 2;
        public const ushort CommandHeaderSize = 32;
        public const ushort ImageGlobalHeaderSize = 64;
        public const ushort ImageSlotHeaderSize = 128;
        public const int ImageSlotCount = 2;
        public const int ConnectionCapacity = 64 * 1024;
        public const int CommandCapacity = 256 * 1024;
    }

    public enum RpcMessageType
    {
        Request = 1,
        Response = 2,
    }

    public enum RpcMessageState
    {
        Empty = 0,
        Writing = 1,
        Ready = 2,
    }

    public enum RpcTransportStatus
    {
        Success = 0,
        Unavailable,
        VersionMismatch,
        Timeout,
        Busy,
        InvalidData,
        PayloadTooLarge,
    }

    public sealed class RpcRequestEnvelope
    {
        public ushort ProtocolVersion { get; set; } = RpcProtocol.ProtocolVersion;
        public string RequestId { get; set; }
        public string Operation { get; set; }
        public int TimeoutMs { get; set; }
        public string PayloadJson { get; set; }
    }

    public sealed class RpcResponseEnvelope
    {
        public ushort ProtocolVersion { get; set; }
        public string RequestId { get; set; }
        public string Operation { get; set; }
        public bool TransportSucceeded { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public long ElapsedMs { get; set; }
        public string PayloadJson { get; set; }
    }

    public sealed class RpcCallResult<TResponse>
    {
        public RpcTransportStatus Status { get; set; }
        public bool TransportSucceeded { get; set; }
        public string RequestId { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public long ElapsedMs { get; set; }
        public TResponse Response { get; set; }

        public static RpcCallResult<TResponse> Failure(
            RpcTransportStatus status,
            string requestId,
            string errorCode,
            string errorMessage)
        {
            return new RpcCallResult<TResponse>
            {
                Status = status,
                TransportSucceeded = false,
                RequestId = requestId ?? string.Empty,
                ErrorCode = errorCode ?? string.Empty,
                ErrorMessage = errorMessage ?? string.Empty,
            };
        }
    }

    public sealed class ProtocolInfo
    {
        public ushort ProtocolVersion { get; set; }
        public string ServerInstanceId { get; set; }
        public string ExePath { get; set; }
        public IList<RpcCameraChannelInfo> CameraChannels { get; set; } = new List<RpcCameraChannelInfo>();
    }

    public sealed class RpcCameraChannelInfo
    {
        public int CameraId { get; set; }
        public int CommandCapacity { get; set; }
        public int ImageCapacity { get; set; }
    }

    public sealed class LegacyCommandRequest
    {
        public string Command { get; set; }
    }

    public sealed class RunScriptRequest
    {
        public string RequestId { get; set; }
        public string TabName { get; set; }
        public IDictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
    }

    public enum SharedPixelFormat
    {
        Unknown = 0,
        Mono8 = 1,
        Bgr24 = 2,
    }

    [Flags]
    public enum SharedImageFlags
    {
        None = 0,
        Realtime = 1,
        Result = 2,
    }

    public sealed class SharedImageFrame
    {
        public long Sequence { get; set; }
        public string ImageId { get; set; }
        public string RequestId { get; set; }
        public long TimestampUnixUs { get; set; }
        public int CameraId { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Stride { get; set; }
        public SharedPixelFormat PixelFormat { get; set; }
        public SharedImageFlags Flags { get; set; }
        public byte[] Pixels { get; set; }
    }

    public sealed class SharedImageFrameEventArgs : EventArgs
    {
        public SharedImageFrame Frame { get; private set; }

        public SharedImageFrameEventArgs(SharedImageFrame frame)
        {
            Frame = frame;
        }
    }

    internal struct RpcCommandHeader
    {
        public uint Magic;
        public ushort ProtocolVersion;
        public ushort HeaderSize;
        public long Sequence;
        public int PayloadLength;
        public RpcMessageType MessageType;
        public RpcMessageState State;
        public int Reserved;
    }

    internal static class RpcProtocolCodec
    {
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        public static byte[] SerializeEnvelope(object envelope)
        {
            return Utf8.GetBytes(JsonConvert.SerializeObject(envelope, Formatting.None));
        }

        public static T DeserializeEnvelope<T>(byte[] bytes)
        {
            return JsonConvert.DeserializeObject<T>(Utf8.GetString(bytes));
        }

        public static void WriteMessage(
            MemoryMappedViewAccessor accessor,
            int capacity,
            long sequence,
            RpcMessageType messageType,
            byte[] payload)
        {
            if (accessor == null)
            {
                throw new ArgumentNullException("accessor");
            }

            payload = payload ?? new byte[0];
            if (payload.Length > capacity - RpcProtocol.CommandHeaderSize)
            {
                throw new ArgumentOutOfRangeException("payload", "RPC 负载超过共享内存容量。");
            }

            accessor.Write(24, (int)RpcMessageState.Writing);
            accessor.WriteArray(RpcProtocol.CommandHeaderSize, payload, 0, payload.Length);
            accessor.Write(0, RpcProtocol.CommandMagic);
            accessor.Write(4, RpcProtocol.ProtocolVersion);
            accessor.Write(6, RpcProtocol.CommandHeaderSize);
            accessor.Write(8, sequence);
            accessor.Write(16, payload.Length);
            accessor.Write(20, (int)messageType);
            accessor.Write(24, (int)RpcMessageState.Ready);
            accessor.Write(28, 0);
            accessor.Flush();
        }

        public static bool TryReadMessage(
            MemoryMappedViewAccessor accessor,
            int capacity,
            RpcMessageType expectedType,
            out RpcCommandHeader header,
            out byte[] payload,
            out string error)
        {
            header = new RpcCommandHeader();
            payload = null;
            error = string.Empty;
            if (accessor == null)
            {
                error = "共享内存访问器为空。";
                return false;
            }

            header.Magic = accessor.ReadUInt32(0);
            header.ProtocolVersion = accessor.ReadUInt16(4);
            header.HeaderSize = accessor.ReadUInt16(6);
            header.Sequence = accessor.ReadInt64(8);
            header.PayloadLength = accessor.ReadInt32(16);
            header.MessageType = (RpcMessageType)accessor.ReadInt32(20);
            header.State = (RpcMessageState)accessor.ReadInt32(24);
            header.Reserved = accessor.ReadInt32(28);

            if (header.Magic != RpcProtocol.CommandMagic)
            {
                error = "RPC Magic 不正确。";
                return false;
            }
            if (header.ProtocolVersion != RpcProtocol.ProtocolVersion || header.HeaderSize != RpcProtocol.CommandHeaderSize)
            {
                error = "RPC 协议版本或头长度不匹配。";
                return false;
            }
            if (header.MessageType != expectedType || header.State != RpcMessageState.Ready)
            {
                error = "RPC 消息类型或状态不正确。";
                return false;
            }
            if (header.PayloadLength < 0 || header.PayloadLength > capacity - RpcProtocol.CommandHeaderSize)
            {
                error = "RPC 负载长度非法。";
                return false;
            }

            payload = new byte[header.PayloadLength];
            accessor.ReadArray(RpcProtocol.CommandHeaderSize, payload, 0, payload.Length);
            return true;
        }

        public static string NormalizeId(string value)
        {
            Guid guid;
            return Guid.TryParse(value, out guid) ? guid.ToString("N") : Guid.NewGuid().ToString("N");
        }

        public static string ReadFixedAscii(MemoryMappedViewAccessor accessor, long offset, int count)
        {
            byte[] bytes = new byte[count];
            accessor.ReadArray(offset, bytes, 0, count);
            int length = Array.IndexOf(bytes, (byte)0);
            if (length < 0)
            {
                length = count;
            }
            return Encoding.ASCII.GetString(bytes, 0, length);
        }
    }
}
