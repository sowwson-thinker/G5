using GKG;
using GKG.Vision;
using Griffins.ImeIOT.Generic.Vision;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using ShareMemRPCLite;

Verify("有效配置", "{\"DriverName\":\"GVision\",\"CameraID\":3,\"EnableFlying\":true}", 3, true);
Verify("空配置", string.Empty, 0, false);
Verify("损坏的 JSON", "{invalid-json", 0, false);
Verify("负数相机编号", "{\"CameraID\":-2,\"EnableFlying\":true}", 0, true);
VerifyVisionContractJson();
VerifyMono8Bmp();
RegressionTests.Run();

Console.WriteLine("GVisionDriver 初始化和视觉契约冒烟测试全部通过。");

static void VerifyMono8Bmp()
{
    var frame = new SharedImageFrame
    {
        Width = 3,
        Height = 2,
        Stride = 3,
        PixelFormat = SharedPixelFormat.Mono8,
        Pixels = new byte[] { 0, 127, 255, 10, 20, 30 }
    };
    byte[] bmp = VisionBmpEncoder.Encode(frame);
    if (bmp[0] != (byte)'B' || bmp[1] != (byte)'M' || BitConverter.ToInt16(bmp, 28) != 8)
    {
        throw new InvalidOperationException("Mono8 未编码为 8 位灰度 BMP。");
    }
    if (BitConverter.ToInt32(bmp, 10) != 14 + 40 + 1024)
    {
        throw new InvalidOperationException("Mono8 BMP 灰度调色板长度不正确。");
    }
}

static void VerifyVisionContractJson()
{
    var source = new GVisionRecipeConfigParams
    {
        MarkParams = new SearchMarkParams
        {
            ScriptParameters = new MarkScriptParameters
            {
                ROISearchRegion = new ROICircle
                {
                    CircleCenter = new Point2D(12.5, 30.25),
                    Radius = 8.75
                },
                ROIModelRegions = new ROIBase[]
                {
                    new ROIRect
                    {
                        LeftTopPoint = new Point2D(1, 2),
                        RightBottomPoint = new Point2D(20, 30),
                        Angle = 3.5
                    },
                    new ROIPolygon
                    {
                        VertexPoints = new List<Point2D>
                        {
                            new Point2D(0, 0),
                            new Point2D(10, 0),
                            new Point2D(5, 6)
                        }
                    }
                }
            }
        },
        BlobParams = new SearchBlobParams
        {
            ScriptParameters = new TwoDScriptParameters
            {
                DetectionPass = new GlueSpotDetectionPass
                {
                    ConditionType = DetectionConditionType.Range,
                    MinDiameter = 0.2,
                    MaxDiameter = 0.8,
                    MaxOffsetXNeg = 1.1,
                    MaxOffsetXPos = 1.2,
                    MaxOffsetYNeg = 1.3,
                    MaxOffsetYPos = 1.4
                },
                ROIList = new List<ROIBase>
                {
                    new ROICircle { CircleCenter = new Point2D(4, 5), Radius = 6 }
                }
            }
        }
    };

    string json = VisionContractJson.Serialize(source);
    GVisionRecipeConfigParams roundTrip = VisionContractJson.Deserialize<GVisionRecipeConfigParams>(json)
        ?? throw new InvalidOperationException("视觉契约 JSON 反序列化返回空对象。");

    if (roundTrip.MarkParams.ScriptParameters.ROISearchRegion is not ROICircle circle ||
        Math.Abs(circle.Radius - 8.75) > 0.0001)
    {
        throw new InvalidOperationException("圆形 ROI 往返失败。");
    }

    if (roundTrip.MarkParams.ScriptParameters.ROIModelRegions?[1] is not ROIPolygon polygon ||
        polygon.VertexPoints.Count != 3)
    {
        throw new InvalidOperationException("多边形 ROI 往返失败。");
    }

    if (roundTrip.BlobParams.ScriptParameters.DetectionPass is not GlueSpotDetectionPass pass ||
        Math.Abs(pass.MaxOffsetYPos - 1.4) > 0.0001)
    {
        throw new InvalidOperationException("检测条件及胶点偏移往返失败。");
    }

}

static void Verify(string caseName, string json, int expectedCameraId, bool expectedEnableFlying)
{
    GVisionDriver driver = (GVisionDriver)RuntimeHelpers.GetUninitializedObject(typeof(GVisionDriver));
    byte[] config = Encoding.UTF8.GetBytes(json);

    ((IVisionDriver)driver).Init(config);

    FieldInfo field = typeof(GVisionDriver).GetField(
        "initParameters",
        BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("找不到 initParameters 字段。");

    GVisionInitParameters parameters = (GVisionInitParameters)(field.GetValue(driver)
        ?? throw new InvalidOperationException("initParameters 初始化后仍为空。"));

    if (parameters.CameraID != expectedCameraId || parameters.EnableFlying != expectedEnableFlying)
    {
        throw new InvalidOperationException(
            $"{caseName}失败：实际 CameraID={parameters.CameraID}、EnableFlying={parameters.EnableFlying}；" +
            $"期望 CameraID={expectedCameraId}、EnableFlying={expectedEnableFlying}。");
    }
}
