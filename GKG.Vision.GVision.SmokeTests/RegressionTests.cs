using GKG;
using GKG.Vision;
using Griffins.ImeIOT.Generic.Vision;
using ShareMemRPCLite;
using System.Text;

internal static class RegressionTests
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    public static void Run()
    {
        Recipe();
        SessionsAndImages();
        Console.WriteLine("回归通过：配方保存、会话幂等/关闭失败、GrabOne、SearchMark、SearchBlob。");
    }
    private static void Recipe()
    {
        var editor = new VisionRecipeParameterEditorViewModel();
        editor.SetData(Encoding.UTF8.GetBytes("""
            {"CalibrationId":"C",
             "MarkParams":{"CameraParameters":{"ExposureValue":1000,"Gain":1},"LightParameters":{"LightProfileAlias":"旧光源","Red":10}},
             "BlobParams":{"ScriptParameters":{"MaxMissingAreaPx2":12,"MaxBreakCount":2,"MaxBreakLengthPx":6,
               "ExpectedGlueROIList":[{"ROIType":1,"CircleCenter":{"X":5,"Y":6},"Radius":7}],
               "DetectionPass":{"PassType":0,"ConditionType":2,"MinArea":3,"MaxArea":8}}}}
            """));
        editor.MarkExposureValue = 2500;
        editor.MarkLightProfileAlias = "新光源";
        editor.MarkLightRed = 40;
        Check(editor.TryApply(), "配方应用失败");
        var recipe = VisionContractJson.Deserialize<GVisionRecipeConfigParams>(Encoding.UTF8.GetString(editor.GetData()))!;
        Check(recipe.MarkParams.CameraParameters.ExposureValue == 2500
            && recipe.MarkParams.LightParameters.LightProfileAlias == "新光源"
            && recipe.MarkParams.LightParameters.Red == 40, "Mark 采集参数保存失败");
        Check(recipe.BlobParams.ScriptParameters.DetectionPass.ConditionType == DetectionConditionType.GreaterThan, "旧判定类型丢失");
        Check(recipe.BlobParams.ScriptParameters.ExpectedGlueROIList.Count == 1
            && recipe.BlobParams.ScriptParameters.MaxBreakCount == 2,
            "期望胶路区域或断胶阈值保存失败");
        editor.SetData(Encoding.UTF8.GetBytes("""
            {"MarkParams":{"CameraParameters":{"ExposureValue":1800},"LightParameters":{"Red":25}},
             "BlobParams":{"ScriptParameters":{"LowThreshold":80,"HighThreshold":180}}}
            """));
        Check(editor.MarkExposureValue == 1800 && editor.MarkLightRed == 25 && editor.BlobLowThreshold == 80, "原始配方读取失败");
        var oldCircle = VisionContractJson.Deserialize<ROIBase>("{\"ROIType\":0,\"CircleCenter\":{\"X\":1,\"Y\":2},\"Radius\":3}");
        Check(oldCircle is ROICircle circle && circle.Radius == 3, "旧圆形 ROI 迁移失败");
    }
    private static void SessionsAndImages()
    {
        var fake = new FakeRpc();
        using var hub = new GVisionConnectionHub(fake);
        var first = new OpenCameraByUserParams { UserName = "operator" };
        var second = new OpenCameraByUserParams { UserName = "operator" };
        var opened = hub.Open(first, "driver1");
        var repeated = hub.Open(second, "driver1");
        Check(repeated.RequestId == second.RequestId && repeated.RequestId != first.RequestId, "幂等 Open 返回旧 RequestId");
        using var frontend = new FrontendVisionService(hub);
        int previewCount = 0;
        frontend.GrabImageSucceeded += (_, _) => previewCount++;
        fake.Emit(Frame("preview", "p", 2));
        Check(previewCount == 1, "先 Open 后创建前端时未订阅已打开的相机");
        fake.CloseBusy = true;
        Check(!hub.Close(opened.SessionId, "", 1000, "driver1").IsOk && hub.FindSession(opened.SessionId) != null, "关闭失败丢失本地会话");
        fake.CloseBusy = false;
        Check(hub.Close(opened.SessionId, "", 1000, "driver1").IsOk && fake.CloseCalls == 2
            && hub.OpenCameraIds.Length == 0, "重复 Open 产生多余引用");
        using var driver = new GVisionDriver(hub);
        var api = (IVisionDriver)driver;
        api.ExecCmd(VisionCmdIDs.OpenCameraByUser, new OpenCameraByUserParams { UserName = "operator" });
        var grab = (GrabOneResult)api.ExecCmd(VisionCmdIDs.GrabOne, new GrabOneParams());
        var mark = (SearchMarkResult)api.ExecCmd(VisionCmdIDs.SearchMark, new SearchMarkParams { ImageId = grab.Image.ImageId });
        Check(mark.IsOk && mark.ImageId == grab.Image.ImageId && mark.RequestId != grab.RequestId,
            "单项识别未保留输入 ImageId 或错误复用了采图 RequestId");
        var automaticMark = (SearchMarkResult)api.ExecCmd(VisionCmdIDs.SearchMark, new SearchMarkParams
        {
            CameraParameters = new CameraParameters { ExposureValue = 1800, Gain = 2 }
        });
        Check(automaticMark.IsOk && fake.LastGrabExposure == 1800
            && fake.LastGrabRequestId == automaticMark.RequestId,
            "普通 SearchMark 未先采新图、未传递原相机参数或未复用业务 RequestId");
        var blob = (TwoDResultBase)api.ExecCmd(VisionCmdIDs.SearchBlob, new SearchBlobParams
        {
            ImageId = grab.Image.ImageId,
            ScriptParameters = new TwoDScriptParameters { DetectionPass = new TotalAreaDetectionPass() }
        });
        Check(blob is TotalAreaTwoDResult area && area.IsOk && area.Area == 123
            && area.Defects.Count == 1 && area.Defects[0].PixelPoints.Count == 2,
            "旧 SearchBlob 调用、测量值或缺陷位置适配失败");
    }
    private static SharedImageFrame Frame(string id, string request, int camera) => new()
    {
        ImageId = id, RequestId = request, CameraId = camera, Width = 3, Height = 1, Stride = 3,
        PixelFormat = SharedPixelFormat.Mono8, Pixels = new byte[] { 0, 127, 255 }
    };
    private sealed class FakeRpc : IGVisionRpcClient
    {
        public string Instance = "server1";
        public string Session = Guid.NewGuid().ToString("N");
        public bool CloseBusy;
        public int CloseCalls;
        public int Reads;
        public int LastGrabExposure;
        public string LastGrabRequestId = string.Empty;
        private readonly Dictionary<string, SharedImageFrame> images = new();
        public event EventHandler<SharedImageFrameEventArgs>? FrameReceived;
        public void Emit(SharedImageFrame frame) => FrameReceived?.Invoke(this, new SharedImageFrameEventArgs(frame));
        public RpcCallResult<TResponse> Execute<TRequest, TResponse>(string operation, int cameraPort, TRequest request, int timeoutMs)
        {
            var parameters = request as VisionRequestBase;
            object response;
            if (operation == VisionCmdIDs.OpenCameraByUser)
                response = new OpenCameraByUserResult { IsOk = true, Connected = true, RequestId = parameters!.RequestId,
                    UserName = "operator", CameraID = 2, CameraAlias = "Camera2", SessionId = Session, ServerInstanceId = Instance };
            else if (operation == VisionCmdIDs.CloseCameraSession)
            {
                CloseCalls++;
                response = new CloseCameraSessionResult { IsOk = !CloseBusy, ErrorCode = CloseBusy ? "V1102" : "", RequestId = parameters!.RequestId };
            }
            else if (operation == VisionCmdIDs.GrabOne)
            {
                var grab = (GrabOneParams)(object)request!;
                LastGrabExposure = grab.CameraParameters.ExposureValue;
                LastGrabRequestId = grab.RequestId;
                string id = Guid.NewGuid().ToString("N");
                images[id] = Frame(id, parameters!.RequestId, cameraPort);
                response = new GrabOneResult { IsOk = true, RequestId = parameters.RequestId, CameraID = cameraPort,
                    Image = new VisionImageInfo { ImageId = id, CameraID = cameraPort, RequestId = parameters.RequestId } };
            }
            else if (operation == VisionCmdIDs.SearchMark)
            {
                var input = (SearchMarkParams)(object)request!;
                Check(images.ContainsKey(input.ImageId), "单项 Mark 未携带有效输入 ImageId");
                response = new SearchMarkResult { IsOk = true, RequestId = input.RequestId, CameraID = cameraPort, ImageId = input.ImageId };
            }
            else if (operation == VisionCmdIDs.SearchBlob)
                response = Newtonsoft.Json.Linq.JObject.FromObject(new
                {
                    IsOk = true,
                    TotalArea = 123,
                    ImageId = ((SearchBlobParams)(object)request!).ImageId,
                    Defects = new[] { new { Type = 1, AreaPx2 = 9.5, PixelPoints = new[] { new { X = 1, Y = 2 }, new { X = 3, Y = 4 } } } }
                });
            else throw new InvalidOperationException("未预期命令：" + operation);
            return new RpcCallResult<TResponse> { TransportSucceeded = true, Response = (TResponse)response };
        }
        public SharedImageFrame ReadImageById(int cameraId, string imageId) { Reads++; return images[imageId]; }
        public bool SetReceiveBitmapCamIndex(int cameraId, bool enabled) => true;
        public void Dispose() { }
    }
}
