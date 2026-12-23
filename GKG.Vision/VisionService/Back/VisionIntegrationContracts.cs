using Griffins.ImeIOT.Generic.Vision;

namespace GKG
{
    /// <summary>
    /// 所有新版视觉请求的公共上下文。
    /// </summary>
    public class VisionRequestBase : Vision_Cmd_Param_Base
    {
        public string RequestId { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public int TimeoutMs { get; set; }
    }

    /// <summary>
    /// 所有新版视觉响应的公共上下文。
    /// </summary>
    public class VisionResponseBase : Vision_Cmd_Response_Base
    {
        public bool IsOk { get; set; }
        public string RequestId { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int CameraID { get; set; } = -1;
        public string CameraAlias { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public long ElapsedMs { get; set; }
    }

    /// <summary>
    /// 视觉集成错误码。
    /// </summary>
    public static class VisionErrorCodes
    {
        public const string UserMappingMissing = "V1001";
        public const string UserMappingDuplicated = "V1002";
        public const string CameraUnavailable = "V1101";
        public const string CameraBusy = "V1102";
        public const string InvalidSession = "V1103";
        public const string CameraParameterOutOfRange = "V1201";
        public const string CameraParameterApplyFailed = "V1202";
        public const string LightApplyFailed = "V1203";
        public const string GrabFailed = "V1301";
        public const string MarkFailed = "V1401";
        public const string GlueFailed = "V1501";
        public const string CalibrationInvalid = "V1601";
        public const string ResourceInvalid = "V1701";
        public const string ScriptFailed = "V1702";
        public const string ProtocolMismatch = "V1801";
        public const string RpcUnavailable = "V1802";
        public const string RpcPayloadInvalid = "V1803";
        public const string InternalError = "V9001";
    }

    public sealed class CameraCatalogParams : VisionRequestBase
    {
        public CameraCatalogParams()
        {
            TimeoutMs = 1000;
        }
    }

    public sealed class CameraCatalogItem
    {
        public int CameraID { get; set; } = -1;
        public string CameraAlias { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceSerial { get; set; } = string.Empty;
        public bool Connected { get; set; }
    }

    public sealed class CameraCatalogResult : VisionResponseBase
    {
        public List<CameraCatalogItem> Cameras { get; set; } = new List<CameraCatalogItem>();
    }

    public sealed class OpenCameraByUserParams : VisionRequestBase
    {
        public OpenCameraByUserParams()
        {
            TimeoutMs = 3000;
        }

        public string UserName { get; set; } = string.Empty;
    }

    public sealed class OpenCameraByUserResult : VisionResponseBase
    {
        public bool Connected { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceSerial { get; set; } = string.Empty;
        public string ServerInstanceId { get; set; } = string.Empty;
    }

    public sealed class CloseCameraSessionParams : VisionRequestBase
    {
        public CloseCameraSessionParams()
        {
            TimeoutMs = 1000;
        }
    }

    public sealed class CloseCameraSessionResult : VisionResponseBase
    {
    }

    public sealed class NumericCapability
    {
        public bool Supported { get; set; }
        public double Current { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public double Increment { get; set; }
        public string Unit { get; set; } = string.Empty;
    }

    public sealed class CameraParameterResult : VisionResponseBase
    {
        public NumericCapability Exposure { get; set; } = new NumericCapability();
        public NumericCapability Gain { get; set; } = new NumericCapability();
    }

    public sealed class GetCameraParametersParams : VisionRequestBase
    {
        public GetCameraParametersParams()
        {
            TimeoutMs = 1000;
        }
    }

    public sealed class SetExposureParams : VisionRequestBase
    {
        public SetExposureParams()
        {
            TimeoutMs = 1000;
        }

        public double ExposureUs { get; set; }
        public double? Gain { get; set; }
    }

    public sealed class SetExposureResult : VisionResponseBase
    {
        public double RequestedExposureUs { get; set; }
        public double AppliedExposureUs { get; set; }
        public double? RequestedGain { get; set; }
        public double? AppliedGain { get; set; }
        public CameraParameterResult Capabilities { get; set; } = new CameraParameterResult();
    }

    public enum VisionPixelFormat
    {
        Unknown = 0,
        Mono8 = 1,
        Bgr24 = 2
    }

    public enum VisionImageEncoding
    {
        None = 0,
        BmpGray8 = 1,
        BmpBgr24 = 2
    }

    public sealed class VisionImageInfo
    {
        public string ImageId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public int CameraID { get; set; } = -1;
        public string CameraAlias { get; set; } = string.Empty;
        public long TimestampUnixUs { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Stride { get; set; }
        public VisionPixelFormat PixelFormat { get; set; }
        public VisionImageEncoding Encoding { get; set; }
        public byte[]? ImageBytes { get; set; }
    }

    public sealed class GrabOneParams : VisionRequestBase
    {
        public GrabOneParams()
        {
            TimeoutMs = 1000;
        }

        public int CameraID { get; set; } = -1;
        public bool IncludeImageBytes { get; set; } = true;
        public CameraParameters CameraParameters { get; set; } = new CameraParameters();
        public LightParameters LightParameters { get; set; } = new LightParameters();
    }

    public sealed class GrabOneResult : VisionResponseBase
    {
        public VisionImageInfo Image { get; set; } = new VisionImageInfo();
    }

    public enum GlueDefectType
    {
        Unknown,
        Missing,
        Broken,
        Excess
    }

    public sealed class GlueDefectResult
    {
        public GlueDefectType Type { get; set; }
        public double AreaPx2 { get; set; }
        public List<Point2D> PixelPoints { get; set; } = new List<Point2D>();
    }

    public enum OverlayType
    {
        Point,
        Cross,
        Line,
        Polyline,
        Rectangle,
        Circle,
        Polygon,
        Text
    }

    public sealed class OverlayPrimitive
    {
        public OverlayType Type { get; set; }
        public List<Point2D> Points { get; set; } = new List<Point2D>();
        public double Radius { get; set; }
        public string Text { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#FFFF0000";
        public double LineWidth { get; set; } = 1;
    }

    public sealed class WorldPoseResult
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string PositionUnit { get; set; } = "mm";
        public string CoordinateSystem { get; set; } = string.Empty;
        public string CalibrationId { get; set; } = string.Empty;
        public string CalibrationVersion { get; set; } = string.Empty;
    }

}
