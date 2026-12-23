using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.Vision;
using ShareMemRPCLite;
using System.Globalization;

namespace GKG
{
    namespace Vision
    {
        public class GVisionInitParameters
        {
            public int CameraID { get; set; } = 0;
            public bool EnableFlying { get; set; } = false;
        }

        /// <summary>
        /// 基于 GVision / ShareMemRPC 的默认视觉驱动。
        /// </summary>
        public class GVisionDriver : IVisionDriver, IDisposable
        {
            /// <summary>
            /// 设置飞拍模式所需的 IO 实例。
            /// </summary>
            /// <param name="ioList">IO 实例列表。</param>
            public virtual void SetIOInstance(List<IStateReadWrite> ioList)
            {
                if (ioList == null || ioList.Count < 2)
                {
                    ChangeCCDOrJet = null;
                    TriggerCCDIO = null;
                    return;
                }

                ChangeCCDOrJet = ioList[0];
                TriggerCCDIO = ioList[1];
            }

            /// <summary>
            /// 触发相机采图。
            /// </summary>
            public virtual void TriggerCCD()
            {
                if (!initParameters.EnableFlying || ChangeCCDOrJet == null || TriggerCCDIO == null)
                {
                    return;
                }

                ChangeCCDOrJet.Write(true);
                TriggerCCDIO.Write(true);
                Thread.Sleep(1);
                TriggerCCDIO.Write(false);
                ChangeCCDOrJet.Write(false);
            }
            #region 常量

            public const string DefaultDriverName = "GVision";

            private const string CreateModelMethod = "CreateModel";
            private const string SearchMarkMethod = "FindModel";
            private const string SearchBlobMethod = "SearchBlob";
            private const string ScanCodeMethod = "ScanCode";
            private const string CalibFor9PtMethod = "CalibFor9Pt";
            private const string CalibForFlyingMethod = "CalibForFlying";
            private const string GrabOneMethod = "GrabOne";
            private const string ModelPathKey = "ModelPath";

            #endregion

            #region 私有字段

            private readonly CallGVision? call;
            private readonly GVisionConnectionHub hub;
            private readonly string sessionOwner = Guid.NewGuid().ToString("N");
            private readonly object driverLock = new();
            private readonly bool ownsHub;
            private string sessionId = string.Empty;
            private int sessionCameraId = -1;
            protected IStateReadWrite ChangeCCDOrJet { get; private set; }
            protected IStateReadWrite TriggerCCDIO { get; private set; }

            private volatile GVisionInitParameters initParameters = new GVisionInitParameters();
            #endregion

            #region 构造函数

            public GVisionDriver()
                : this(new GVisionConnectionHub())
            {
                ownsHub = true;
            }

            /// <summary>
            /// 使用指定调用器初始化视觉驱动。
            /// </summary>
            /// <param name="call">GVision 调用器。</param>
            public GVisionDriver(CallGVision call)
            {
                this.call = call ?? throw new ArgumentNullException(nameof(call));
                hub = new GVisionConnectionHub(new GVisionRpcClient(call));
                ownsHub = true;
            }

            internal GVisionDriver(GVisionConnectionHub hub)
            {
                this.hub = hub ?? throw new ArgumentNullException(nameof(hub));
                call = hub.LegacyCall;
            }

            #endregion

            #region 公有属性

            public string DriverName => DefaultDriverName;

            public string SessionId => sessionId;

            public int CameraID => sessionCameraId;

            #endregion

            #region 公有方法

            /// <summary>
            /// 获取飞拍结果。
            /// </summary>
            /// <returns>飞拍结果。</returns>
            private FlyingRst GetFlyingRst()
            {
                if (call == null)
                {
                    return new FlyingRst(Array.Empty<Point2D>());
                }
                call.WaitRst(initParameters.CameraID, out SGVisionRtn _, 60000);
                return new FlyingRst(Array.Empty<Point2D>());
            }

            /// <summary>
            /// 执行一次取图。
            /// </summary>
            private void GrabOne()
            {
                if (!initParameters.EnableFlying)
                {
                    GrabOne(new GrabOneParams());
                    return;
                }

                int cameraId = initParameters.CameraID;
                call?.RunNoWait(GrabOneMethod, cameraId);
                TriggerCCD();
                call?.WaitRst(cameraId, out SGVisionRtn _, 4000);
            }

            /// <summary>
            /// 预处理图像。
            /// </summary>
            /// <param name="preprocessParam">预处理参数。</param>
            /// <returns>预处理结果字节数组。</returns>
            private byte[] Preprocess(byte[] preprocessParam)
            {
                throw new NotSupportedException($"{DriverName}.Preprocess 暂不支持。");
            }

            /// <summary>
            /// 创建模板模型。
            /// </summary>
            /// <param name="searchMarkParams">模板参数。</param>
            private void CreateModel(SearchMarkParams searchMarkParams)
            {
                var prms = CreateModelPathParams(searchMarkParams.ModelPath);
                call.RunNoWait(CreateModelMethod, initParameters.CameraID, prms.ToArray());
            }

            /// <summary>
            /// 搜索 Mark 模型。
            /// </summary>
            /// <param name="searchMarkParams">搜索参数。</param>
            /// <returns>Mark 搜索结果。</returns>
            private SearchMarkResult SearchMark(SearchMarkParams searchMarkParams)
            {
                PrepareRequest(searchMarkParams);
                var session = hub.FindSession(searchMarkParams.SessionId);
                int cameraId = session?.CameraID ?? initParameters.CameraID;

                // 飞拍仍沿用原有触发/等待链路；普通模式统一先抓取一张新的业务原图。
                if (initParameters.EnableFlying && string.IsNullOrWhiteSpace(searchMarkParams.ImageId))
                {
                    var prms = CreateMarkParameters(searchMarkParams);
                    SGVisionRtn flying = RunAndWaitAfterTrigger(SearchMarkMethod,
                        Math.Max(1, searchMarkParams.TimeoutMs), prms.ToArray());
                    return BuildMarkResult(flying, searchMarkParams.RequestId, cameraId);
                }

                if (string.IsNullOrWhiteSpace(searchMarkParams.ImageId))
                {
                    GrabOneResult grabbed = GrabOne(new GrabOneParams
                    {
                        RequestId = searchMarkParams.RequestId,
                        SessionId = searchMarkParams.SessionId,
                        CameraID = cameraId,
                        TimeoutMs = searchMarkParams.TimeoutMs,
                        IncludeImageBytes = false,
                        CameraParameters = searchMarkParams.CameraParameters,
                        LightParameters = searchMarkParams.LightParameters,
                    });
                    if (!grabbed.IsOk)
                        return new SearchMarkResult
                        {
                            RequestId = searchMarkParams.RequestId,
                            SessionId = searchMarkParams.SessionId,
                            CameraID = cameraId,
                            ErrorCode = grabbed.ErrorCode,
                            ErrorMessage = grabbed.ErrorMessage,
                        };
                    searchMarkParams.ImageId = grabbed.Image.ImageId;
                }

                searchMarkParams.CameraParameters ??= new CameraParameters();
                searchMarkParams.CameraParameters.CameraIndex = cameraId;
                RpcCallResult<SearchMarkResult> reply = hub.Execute<SearchMarkParams, SearchMarkResult>(
                    VisionCmdIDs.SearchMark, cameraId, searchMarkParams, Math.Max(1, searchMarkParams.TimeoutMs));
                return GVisionConnectionHub.Unwrap(reply, searchMarkParams.RequestId, new SearchMarkResult
                {
                    RequestId = searchMarkParams.RequestId,
                    SessionId = searchMarkParams.SessionId,
                    CameraID = cameraId,
                    ImageId = searchMarkParams.ImageId,
                });
            }

            /// <summary>
            /// 执行 Blob 搜索。
            /// </summary>
            /// <param name="searchBlobParams">Blob 搜索参数。</param>
            /// <returns>二维检测结果。</returns>
            private TwoDResultBase SearchBlob(SearchBlobParams searchBlobParams)
            {
                PrepareRequest(searchBlobParams);
                var session = hub.FindSession(searchBlobParams.SessionId);
                int cameraId = session?.CameraID ?? initParameters.CameraID;

                if (initParameters.EnableFlying && string.IsNullOrWhiteSpace(searchBlobParams.ImageId))
                {
                    SGVisionRtn flying = RunAndWaitAfterTrigger(SearchBlobMethod,
                        Math.Max(1, searchBlobParams.TimeoutMs), CreateBlobParameters(searchBlobParams).ToArray());
                    return BuildBlobResult(searchBlobParams, flying, cameraId);
                }

                if (string.IsNullOrWhiteSpace(searchBlobParams.ImageId))
                {
                    GrabOneResult grabbed = GrabOne(new GrabOneParams
                    {
                        RequestId = searchBlobParams.RequestId,
                        SessionId = searchBlobParams.SessionId,
                        CameraID = cameraId,
                        TimeoutMs = searchBlobParams.TimeoutMs,
                        IncludeImageBytes = false,
                        CameraParameters = searchBlobParams.CameraParameters,
                        LightParameters = searchBlobParams.LightParameters,
                    });
                    if (!grabbed.IsOk)
                        return NewBlobResult(searchBlobParams, cameraId, grabbed.ErrorCode, grabbed.ErrorMessage);
                    searchBlobParams.ImageId = grabbed.Image.ImageId;
                }

                searchBlobParams.CameraParameters ??= new CameraParameters();
                searchBlobParams.CameraParameters.CameraIndex = cameraId;
                RpcCallResult<Newtonsoft.Json.Linq.JObject> reply = hub.Execute<SearchBlobParams, Newtonsoft.Json.Linq.JObject>(
                    VisionCmdIDs.SearchBlob, cameraId, searchBlobParams, Math.Max(1, searchBlobParams.TimeoutMs));
                return BuildBlobResult(searchBlobParams, reply.Response, reply.TransportSucceeded,
                    reply.ErrorCode, reply.ErrorMessage, cameraId);
            }

            /// <summary>
            /// 搜索直线。
            /// </summary>
            /// <param name="searchLineParams">搜索参数。</param>
            /// <returns>搜索结果字节数组。</returns>
            private byte[] SearchLine(byte[] searchLineParams)
            {
                throw new NotSupportedException($"{DriverName}.SearchLine 暂不支持。");
            }

            /// <summary>
            /// 搜索圆。
            /// </summary>
            /// <param name="searchCircleParams">搜索参数。</param>
            /// <returns>搜索结果字节数组。</returns>
            private byte[] SearchCircle(byte[] searchCircleParams)
            {
                throw new NotSupportedException($"{DriverName}.SearchCircle 暂不支持。");
            }

            /// <summary>
            /// 搜索轮廓。
            /// </summary>
            /// <param name="searchContourParams">搜索参数。</param>
            /// <returns>搜索结果字节数组。</returns>
            private byte[] SearchContour(byte[] searchContourParams)
            {
                throw new NotSupportedException($"{DriverName}.SearchContour 暂不支持。");
            }

            /// <summary>
            /// 执行九点标定。
            /// </summary>
            /// <param name="searchMarkParams">标定参数。</param>
            /// <returns>标定结果点。</returns>
            private Point2D CalibrateFor9Pt(SearchMarkParams searchMarkParams)
            {
                var prms = CreateModelPathParams(searchMarkParams.ModelPath);
                call.RunAndWaitRst(CalibFor9PtMethod, initParameters.CameraID, out SGVisionRtn rst, prms.ToArray());

                double[] hvHomMat2D = GetHomographyMatrix(rst);
                double x1 = 0, y1 = 0, x2 = 0, y2 = 0;
                MapPoint2d(1, 1, ref y1, ref x1, hvHomMat2D);
                MapPoint2d(2, 2, ref y2, ref x2, hvHomMat2D);
                return new Point2D(Math.Abs(x1 - x2), Math.Abs(y1 - y2));
            }

            /// <summary>
            /// 执行飞拍标定。
            /// </summary>
            /// <param name="searchMarkParams">标定参数。</param>
            private void CalibForFlying(SearchMarkParams searchMarkParams)
            {
                var prms = CreateModelPathParams(searchMarkParams.ModelPath);
                call.RunAndWaitRst(CalibForFlyingMethod, initParameters.CameraID, out SGVisionRtn rst, prms.ToArray());

                double[] hvHomMat2D = GetHomographyMatrix(rst);
                double x1 = 0, y1 = 0, x2 = 0, y2 = 0;
                MapPoint2d(1, 1, ref y1, ref x1, hvHomMat2D);
                MapPoint2d(2, 2, ref y2, ref x2, hvHomMat2D);
            }

            /// <summary>
            /// 执行坐标转换。
            /// </summary>
            /// <param name="imagePoint">图像坐标点。</param>
            /// <param name="transformParam">转换参数。</param>
            /// <returns>转换后的物理坐标点。</returns>
            private Point2D CoordinateTransform(Point2D imagePoint, byte[] transformParam)
            {
                var parameters = new CoordinateTransformParams(imagePoint, transformParam)
                {
                    RequestId = Guid.NewGuid().ToString("N"),
                    SessionId = sessionId,
                };
                CoordinateTransformResponse response = CoordinateTransform(parameters);
                if (!response.IsOk || response.WorldPose == null)
                    throw new InvalidOperationException(string.IsNullOrWhiteSpace(response.ErrorMessage)
                        ? "旧 TransformParam 没有可验证的标定格式，请改用带 CalibrationId 的 CoordinateTransformParams。"
                        : response.ErrorMessage);
                return new Point2D(response.WorldPose.X, response.WorldPose.Y);
            }

            private CameraCatalogResult GetCameraCatalog(CameraCatalogParams parameters)
            {
                parameters.RequestId = GVisionConnectionHub.NormalizeRequestId(parameters.RequestId);
                RpcCallResult<CameraCatalogResult> callResult = hub.Execute<CameraCatalogParams, CameraCatalogResult>(
                    VisionCmdIDs.GetCameraCatalog, -1, parameters, Math.Max(1, parameters.TimeoutMs));
                return GVisionConnectionHub.Unwrap(callResult, parameters.RequestId, new CameraCatalogResult());
            }

            private OpenCameraByUserResult OpenCameraByUser(OpenCameraByUserParams parameters)
            {
                var previous = hub.FindSession(sessionId);
                if (previous != null && !string.Equals(previous.UserName.Trim(), parameters.UserName?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    var closed = CloseCameraSession(new CloseCameraSessionParams());
                    if (!closed.IsOk) return new OpenCameraByUserResult { RequestId = GVisionConnectionHub.NormalizeRequestId(parameters.RequestId),
                        ErrorCode = closed.ErrorCode, ErrorMessage = "切换用户前关闭原会话失败：" + closed.ErrorMessage };
                }
                OpenCameraByUserResult result = hub.Open(parameters, sessionOwner);
                if (result.IsOk)
                {
                    sessionId = result.SessionId;
                    sessionCameraId = result.CameraID;
                }
                return result;
            }

            private CloseCameraSessionResult CloseCameraSession(CloseCameraSessionParams parameters)
            {
                string requestedSession = string.IsNullOrWhiteSpace(parameters.SessionId) ? sessionId : parameters.SessionId;
                CloseCameraSessionResult result = hub.Close(requestedSession, parameters.RequestId, parameters.TimeoutMs, sessionOwner);
                if (result.IsOk && string.Equals(requestedSession, sessionId, StringComparison.OrdinalIgnoreCase))
                {
                    sessionId = string.Empty;
                    sessionCameraId = -1;
                }
                return result;
            }

            private CameraParameterResult GetCameraParameters(GetCameraParametersParams parameters) =>
                ExecuteBusiness<GetCameraParametersParams, CameraParameterResult>(
                    VisionCmdIDs.GetCameraParameters, parameters, new CameraParameterResult());

            private SetExposureResult SetExposure(SetExposureParams parameters) =>
                ExecuteBusiness<SetExposureParams, SetExposureResult>(
                    VisionCmdIDs.SetExposure, parameters, new SetExposureResult());

            private GrabOneResult GrabOne(GrabOneParams parameters)
            {
                PrepareRequest(parameters);
                int cameraId = parameters.CameraID >= 0 ? parameters.CameraID : sessionCameraId >= 0 ? sessionCameraId : initParameters.CameraID;
                if (string.IsNullOrWhiteSpace(parameters.SessionId)) parameters.CameraID = cameraId;
                RpcCallResult<GrabOneResult> callResult = hub.Execute<GrabOneParams, GrabOneResult>(
                    VisionCmdIDs.GrabOne, cameraId, parameters, Math.Max(1, parameters.TimeoutMs));
                GrabOneResult result = GVisionConnectionHub.Unwrap(callResult, parameters.RequestId, new GrabOneResult());
                CaptureResultImage(result, result.Image, parameters.IncludeImageBytes);
                return result;
            }

            private CoordinateTransformResponse CoordinateTransform(CoordinateTransformParams parameters) =>
                ExecuteBusiness<CoordinateTransformParams, CoordinateTransformResponse>(
                    VisionCmdIDs.CoordinateTransform, parameters, new CoordinateTransformResponse());

            private TResponse ExecuteBusiness<TRequest, TResponse>(
                string operation, TRequest parameters, TResponse fallback)
                where TRequest : VisionRequestBase
                where TResponse : VisionResponseBase
            {
                PrepareRequest(parameters);
                var session = hub.FindSession(parameters.SessionId);
                if (session == null)
                {
                    fallback.RequestId = parameters.RequestId;
                    fallback.SessionId = parameters.SessionId;
                    fallback.ErrorCode = VisionErrorCodes.InvalidSession;
                    fallback.ErrorMessage = "请先通过 OpenCameraByUser 建立有效会话。";
                    return fallback;
                }
                RpcCallResult<TResponse> callResult = hub.Execute<TRequest, TResponse>(
                    operation, session.CameraID, parameters, Math.Max(1, parameters.TimeoutMs));
                return GVisionConnectionHub.Unwrap(callResult, parameters.RequestId, fallback);
            }

            private void PrepareRequest(VisionRequestBase parameters)
            {
                parameters.RequestId = GVisionConnectionHub.NormalizeRequestId(parameters.RequestId);
                if (string.IsNullOrWhiteSpace(parameters.SessionId)) parameters.SessionId = sessionId;
                if (parameters.TimeoutMs <= 0) parameters.TimeoutMs = 1000;
            }

            private void CaptureResultImage(VisionResponseBase result, VisionImageInfo image, bool includeBytes, string inputImageId = "")
            {
                if (image == null || string.IsNullOrWhiteSpace(image.ImageId)) return;
                try
                {
                    SharedImageFrame frame = hub.ReadImageById(result.CameraID, image.ImageId);
                    if ((string.IsNullOrEmpty(inputImageId) ? frame.RequestId != result.RequestId : frame.ImageId != inputImageId)
                        || frame.CameraId != image.CameraID)
                        throw new InvalidOperationException("图像与业务结果的 RequestId/CameraID 不一致。");
                    if (includeBytes)
                    {
                        image.ImageBytes = VisionBmpEncoder.Encode(frame);
                        image.Encoding = frame.PixelFormat == SharedPixelFormat.Mono8 ? VisionImageEncoding.BmpGray8 : VisionImageEncoding.BmpBgr24;
                    }
                }
                catch (Exception error) when (error is InvalidOperationException || error is ArgumentException)
                {
                    result.IsOk = false;
                    if (string.IsNullOrEmpty(result.ErrorCode)) result.ErrorCode = VisionErrorCodes.RpcPayloadInvalid;
                    result.ErrorMessage += " 结果图像读取失败：" + error.Message;
                }
            }

            public void Dispose()
            {
                lock (driverLock)
                {
                    if (!string.IsNullOrEmpty(sessionId))
                    {
                        var closed = CloseCameraSession(new CloseCameraSessionParams());
                        if (!closed.IsOk && closed.ErrorCode != VisionErrorCodes.InvalidSession)
                            throw new InvalidOperationException("关闭视觉会话失败，请稍后重试释放：" + closed.ErrorMessage);
                        sessionId = string.Empty;
                        sessionCameraId = -1;
                    }
                    if (ownsHub) hub.Dispose();
                }
            }

            /// <summary>
            /// 执行检测。
            /// </summary>
            /// <param name="detectParam">检测参数。</param>
            /// <returns>检测结果。</returns>
            private bool Detect(byte[] detectParam)
            {
                throw new NotSupportedException($"{DriverName}.Detect 暂不支持。");
            }

            /// <summary>
            /// 执行扫码。
            /// </summary>
            /// <param name="scanCodeParams">扫码参数。</param>
            /// <returns>扫码结果。</returns>
            private ScanCodeResult ScanCode(ScanCodeParams scanCodeParams)
            {
                var prms = CreateModelPathParams(scanCodeParams.ModelPath);
                var rst = RunAndWaitAfterTrigger(ScanCodeMethod, 4000, prms.ToArray());

                if (rst.StringDic != null && rst.StringDic.TryGetValue("Code", out string codeRst))
                {
                    return new ScanCodeResult(codeRst);
                }

                return new ScanCodeResult(string.Empty);
            }

            #endregion

            #region 受保护方法


            #endregion

            #region 私有方法

            private static List<Tuple<string, string>> CreateMarkParameters(SearchMarkParams value)
            {
                var result = CreateModelPathParams(value.ModelPath);
                result.Add(CreateParam("mmPerPixel", value.mmPerPixel));
                result.Add(CreateParam("Score", value.ScriptParameters.MarkModelParameters.Score));
                result.Add(CreateParam("Angle", value.ScriptParameters.MarkModelParameters.Angle));
                result.Add(CreateParam("SearchRadio", value.ScriptParameters.MarkModelParameters.SearchRadio));
                return result;
            }

            private static List<Tuple<string, string>> CreateBlobParameters(SearchBlobParams value)
            {
                var result = CreateModelPathParams(value.ModelPath);
                TwoDScriptParameters script = value.ScriptParameters ?? new TwoDScriptParameters();
                result.Add(CreateParam("LowThreshold", script.LowThreshold));
                result.Add(CreateParam("HighThreshold", script.HighThreshold));
                result.Add(CreateParam("Rectangularity", script.Rectangularity));
                result.Add(CreateParam("NoiseFilterValue", script.NoiseFilterValue));
                result.Add(CreateParam("TargetSewingValue", script.TargetSewingValue));
                result.Add(CreateParam("AreaFilteringMinValue", script.AreaFilteringMinValue));
                result.Add(CreateParam("AreaFilteringMaxValue", script.AreaFilteringMaxValue));
                result.Add(CreateParam("Polarity", (int)script.Polarity));
                return result;
            }

            private static SearchMarkResult BuildMarkResult(SGVisionRtn rst, string requestId, int cameraId)
            {
                return new SearchMarkResult
                {
                    IsOk = string.IsNullOrEmpty(rst.ErrorMsg) && GetBool(rst, "IsOk"),
                    RequestId = GVisionConnectionHub.NormalizeRequestId(requestId),
                    CameraID = cameraId,
                    ErrorCode = string.IsNullOrEmpty(rst.ErrorMsg) ? string.Empty : VisionErrorCodes.ScriptFailed,
                    ErrorMessage = rst.ErrorMsg ?? string.Empty,
                    PixelPoint = new Point2D(GetDouble(rst, "PixelX", GetDouble(rst, "CenterX")),
                        GetDouble(rst, "PixelY", GetDouble(rst, "CenterY"))),
                    Offset = new Point2D(GetDouble(rst, "OffsetX"), GetDouble(rst, "OffsetY")),
                    Angle = GetDouble(rst, "Angle"),
                    ScaleX = GetDouble(rst, "ScaleX", 1),
                    ScaleY = GetDouble(rst, "ScaleY", 1),
                    Score = GetDouble(rst, "Score", GetDouble(rst, "outScores"))
                };
            }

            private static TwoDResultBase NewBlobResult(SearchBlobParams parameters, int cameraId, string code, string message)
            {
                TwoDResultBase result = TwoDResultBase.Create(parameters.ScriptParameters.DetectionPass.PassType);
                result.RequestId = GVisionConnectionHub.NormalizeRequestId(parameters.RequestId);
                result.SessionId = parameters.SessionId;
                result.CameraID = cameraId;
                result.ImageId = parameters.ImageId;
                result.ErrorCode = code;
                result.ErrorMessage = message;
                return result;
            }

            private static TwoDResultBase BuildBlobResult(SearchBlobParams parameters, SGVisionRtn rst, int cameraId)
            {
                TwoDResultBase result = NewBlobResult(parameters, cameraId,
                    string.IsNullOrEmpty(rst.ErrorMsg) ? string.Empty : VisionErrorCodes.ScriptFailed, rst.ErrorMsg ?? string.Empty);
                result.IsOk = string.IsNullOrEmpty(rst.ErrorMsg) && GetBool(rst, "IsOk");
                ApplyBlobMeasurements(result, name => GetDouble(rst, name),
                    name => rst.IntDic != null && rst.IntDic.TryGetValue(name, out int value) ? value : 0);
                if (!result.IsOk && string.IsNullOrEmpty(result.ErrorCode)) result.ErrorCode = VisionErrorCodes.GlueFailed;
                return result;
            }

            private static TwoDResultBase BuildBlobResult(SearchBlobParams parameters,
                Newtonsoft.Json.Linq.JObject? response, bool transportSucceeded, string transportCode,
                string transportMessage, int cameraId)
            {
                TwoDResultBase result = NewBlobResult(parameters, cameraId,
                    transportSucceeded ? string.Empty : transportCode, transportSucceeded ? string.Empty : transportMessage);
                if (!transportSucceeded || response == null) return result;
                result.IsOk = response.Value<bool?>("IsOk") == true;
                result.ImageId = response.Value<string>("ImageId") ?? parameters.ImageId;
                result.ErrorCode = response.Value<string>("ErrorCode") ?? (result.IsOk ? string.Empty : VisionErrorCodes.GlueFailed);
                result.ErrorMessage = response.Value<string>("ErrorMessage") ?? string.Empty;
                ApplyBlobMeasurements(result,
                    name => response.Value<double?>(name) ?? 0,
                    name => response.Value<int?>(name) ?? 0);
                foreach (Newtonsoft.Json.Linq.JObject defect in response["Defects"]?.OfType<Newtonsoft.Json.Linq.JObject>()
                    ?? Enumerable.Empty<Newtonsoft.Json.Linq.JObject>())
                {
                    var item = new GlueDefectResult
                    {
                        Type = (GlueDefectType)(defect.Value<int?>("Type") ?? 0),
                        AreaPx2 = defect.Value<double?>("AreaPx2") ?? 0,
                    };
                    ReadPoints(defect["PixelPoints"], item.PixelPoints);
                    result.Defects.Add(item);
                }
                foreach (Newtonsoft.Json.Linq.JObject overlay in response["Overlays"]?.OfType<Newtonsoft.Json.Linq.JObject>()
                    ?? Enumerable.Empty<Newtonsoft.Json.Linq.JObject>())
                {
                    var item = new OverlayPrimitive
                    {
                        Type = (OverlayType)(overlay.Value<int?>("Type") ?? 0),
                        Radius = overlay.Value<double?>("Radius") ?? 0,
                        Text = overlay.Value<string>("Text") ?? string.Empty,
                        ColorHex = overlay.Value<string>("ColorHex") ?? "#FFFF0000",
                        LineWidth = overlay.Value<double?>("LineWidth") ?? 1,
                    };
                    ReadPoints(overlay["Points"], item.Points);
                    result.Overlays.Add(item);
                }
                return result;
            }

            private static void ReadPoints(Newtonsoft.Json.Linq.JToken? token, List<Point2D> target)
            {
                if (token == null) return;
                foreach (Newtonsoft.Json.Linq.JObject point in token.OfType<Newtonsoft.Json.Linq.JObject>())
                    target.Add(new Point2D(point.Value<double?>("X") ?? 0, point.Value<double?>("Y") ?? 0));
            }

            private static void ApplyBlobMeasurements(TwoDResultBase result,
                Func<string, double> number, Func<string, int> integer)
            {
                result.BreakCount = integer("BreakCount");
                result.MaxBreakLengthPx = number("MaxBreakLengthPx");
                result.MinThreshold = number("MinThreshold");
                result.MaxThreshold = number("MaxThreshold");
                switch (result)
                {
                    case TotalAreaTwoDResult area: area.Area = number("TotalArea"); break;
                    case GlueSpotCountTwoDResult count: count.Count = integer("BlobCount"); break;
                    case MaxGlueSpotAreaTwoDResult maxArea: maxArea.MaxArea = number("MaxBlobArea"); break;
                    case MissingGlueSpotTwoDResult missing: missing.MaxArea = number("MissingArea"); break;
                }
            }

            /// <summary>
            /// 创建字符串参数项。
            /// </summary>
            /// <param name="key">参数键。</param>
            /// <param name="value">参数值。</param>
            /// <returns>参数键值对。</returns>
            private static Tuple<string, string> CreateParam(string key, string value)
            {
                return new Tuple<string, string>(key, value);
            }

            /// <summary>
            /// 创建数值参数项。
            /// </summary>
            /// <param name="key">参数键。</param>
            /// <param name="value">参数值。</param>
            /// <returns>参数键值对。</returns>
            private static Tuple<string, string> CreateParam(string key, double value)
            {
                return CreateParam(key, value.ToString(CultureInfo.InvariantCulture));
            }

            /// <summary>
            /// 从结果中读取布尔值。
            /// </summary>
            /// <param name="rst">视觉返回结果。</param>
            /// <param name="key">键名。</param>
            /// <param name="defaultValue">默认值。</param>
            /// <returns>布尔值结果。</returns>
            private static bool GetBool(SGVisionRtn rst, string key, bool defaultValue = false)
            {
                if (rst.BoolDic != null && rst.BoolDic.TryGetValue(key, out bool value))
                {
                    return value;
                }

                return defaultValue;
            }

            /// <summary>
            /// 从结果中读取双精度值。
            /// </summary>
            /// <param name="rst">视觉返回结果。</param>
            /// <param name="key">键名。</param>
            /// <param name="defaultValue">默认值。</param>
            /// <returns>双精度结果。</returns>
            private static double GetDouble(SGVisionRtn rst, string key, double defaultValue = 0)
            {
                if (rst.DoubleDic != null && rst.DoubleDic.TryGetValue(key, out double value))
                {
                    return value;
                }

                return defaultValue;
            }

            /// <summary>
            /// 从结果中提取九宫格单应矩阵。
            /// </summary>
            /// <param name="rst">视觉返回结果。</param>
            /// <returns>单应矩阵数组。</returns>
            private static double[] GetHomographyMatrix(SGVisionRtn rst)
            {
                double[] hvHomMat2D = new double[9];
                if (rst.DoubleDic == null)
                {
                    return hvHomMat2D;
                }

                for (int i = 0; i < 9; i++)
                {
                    rst.DoubleDic.TryGetValue($"dOutMat9{i}", out hvHomMat2D[i]);
                }

                return hvHomMat2D;
            }

            /// <summary>
            /// 根据映射矩阵计算目标坐标。
            /// </summary>
            /// <param name="row">行坐标。</param>
            /// <param name="col">列坐标。</param>
            /// <param name="y">输出 Y 坐标。</param>
            /// <param name="x">输出 X 坐标。</param>
            /// <param name="mapMatrix">映射矩阵。</param>
            private static void MapPoint2d(double row, double col, ref double y, ref double x, double[] mapMatrix)
            {
                y = row * mapMatrix[0] + col * mapMatrix[1] + mapMatrix[2];
                x = row * mapMatrix[3] + col * mapMatrix[4] + mapMatrix[5];
            }

            /// <summary>
            /// 创建模型路径参数集合。
            /// </summary>
            /// <param name="modelPath">模型路径。</param>
            /// <returns>参数集合。</returns>
            private static List<Tuple<string, string>> CreateModelPathParams(string modelPath)
            {
                return new List<Tuple<string, string>>
                {
                    CreateParam(ModelPathKey, modelPath)
                };
            }

            /// <summary>
            /// 触发相机后等待视觉结果返回。
            /// </summary>
            /// <param name="method">执行方法名。</param>
            /// <param name="timeout">超时时间。</param>
            /// <param name="prms">方法参数。</param>
            /// <returns>视觉返回结果。</returns>
            private SGVisionRtn RunAndWaitAfterTrigger(string method, int timeout, params Tuple<string, string>[] prms)
            {
                int cameraId = initParameters.CameraID;
                call.RunNoWait(method, cameraId, prms);
                TriggerCCD();
                call.WaitRst(cameraId, out SGVisionRtn rst, (uint)timeout);
                return rst;
            }

            #endregion

            #region 接口
            /// <summary>
            /// 使用配置数据初始化视觉驱动。
            /// </summary>
            /// <param name="cfgInfo">配置数据字节数组。</param>
            void IVisionDriver.Init(byte[] cfgInfo)
            {
                global::GKG.VisionInitParameters parameters =
                    VisionJson.FromBytes<global::GKG.VisionInitParameters>(cfgInfo);

                initParameters = new GVisionInitParameters
                {
                    CameraID = Math.Max(0, parameters.CameraID),
                    EnableFlying = parameters.EnableFlying
                };
            }

            /// <summary>
            /// 执行指定视觉命令。
            /// </summary>
            /// <param name="cmdID">命令标识。</param>
            /// <param name="param">命令参数。</param>
            /// <returns>命令执行结果。</returns>
            Vision_Cmd_Response_Base IVisionDriver.ExecCmd(string cmdID, Vision_Cmd_Param_Base param)
            {
                lock (driverLock) return ExecuteCommand(cmdID, param);
            }

            private Vision_Cmd_Response_Base ExecuteCommand(string cmdID, Vision_Cmd_Param_Base param)
            {
                switch(cmdID)
                {
                    case VisionCmdIDs.GetCameraCatalog:
                        return GetCameraCatalog(param as CameraCatalogParams
                            ?? throw new ArgumentException("GetCameraCatalog 参数类型错误。", nameof(param)));
                    case VisionCmdIDs.OpenCameraByUser:
                        return OpenCameraByUser(param as OpenCameraByUserParams
                            ?? throw new ArgumentException("OpenCameraByUser 参数类型错误。", nameof(param)));
                    case VisionCmdIDs.CloseCameraSession:
                        return CloseCameraSession(param as CloseCameraSessionParams
                            ?? throw new ArgumentException("CloseCameraSession 参数类型错误。", nameof(param)));
                    case VisionCmdIDs.GetCameraParameters:
                        return GetCameraParameters(param as GetCameraParametersParams
                            ?? throw new ArgumentException("GetCameraParameters 参数类型错误。", nameof(param)));
                    case VisionCmdIDs.SetExposure:
                        return SetExposure(param as SetExposureParams
                            ?? throw new ArgumentException("SetExposure 参数类型错误。", nameof(param)));
                    case VisionCmdIDs.GetFlyingRst:
                        {
                            return GetFlyingRst();
                        }
                    case VisionCmdIDs.GrabOne:
                        {
                            if (param is GrabOneParams grabOneParams)
                            {
                                return GrabOne(grabOneParams);
                            }
                            GrabOne();
                        }
                        break;
                    case VisionCmdIDs.CreateModel:
                        {
                            if(param is SearchMarkParams createModelParam)
                            {
                                CreateModel(createModelParam);
                            }
                        }
                        break;
                    case VisionCmdIDs.SearchMark:
                        {
                            if (param is SearchMarkParams searchModelParam)
                            {
                                return SearchMark(searchModelParam);
                            }
                        }
                        break;
                    case VisionCmdIDs.SearchBlob:
                        {
                            if(param is SearchBlobParams searchBlobParams)
                            {
                                return SearchBlob(searchBlobParams);
                            }
                        }
                        break;
                    case VisionCmdIDs.CalibrateFor9Pt:
                        {
                            if (param is SearchMarkParams CalibrateFor9PtParam)
                            {
                                return new CalibrateFor9PtRespose(CalibrateFor9Pt(CalibrateFor9PtParam));
                            }
                        }
                        break;
                    case VisionCmdIDs.CalibForFlying:
                        {
                            if (param is SearchMarkParams calibForFlyingParam)
                            {
                                CalibForFlying(calibForFlyingParam);
                            }
                        }
                        break;
                    case VisionCmdIDs.CoordinateTransform:
                        {
                            if (param is CoordinateTransformParams coordinateTransformparams)
                            {
                                return CoordinateTransform(coordinateTransformparams);
                            }
                        }
                        break;
                    case VisionCmdIDs.ScanCode:
                        {
                            if (param is ScanCodeParams scanCodeParams)
                                return ScanCode(scanCodeParams);
                        }
                        break;
                    case VisionCmdIDs.SetIOInstance:
                        {
                            if (param is SetIOInstanceParams setIOInstanceParams)
                            {
                                SetIOInstance(new List<IStateReadWrite> { setIOInstanceParams.ChangeCCDOrJet, setIOInstanceParams.TriggerCCDIO });
                            }
                        }
                        break;
                    default:
                        throw new NotImplementedException($"{DefaultDriverName}暂时不支持{cmdID}");
                }
                return null!;
            }
            #endregion
        }
    }
}
