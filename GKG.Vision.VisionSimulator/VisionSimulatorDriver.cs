using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.Vision;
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
        /// 基于 GVision / ShareMemRPC 的默认视觉驱动  /// </summary>
        public class VisionSimulatorDriver : IVisionDriver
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
            protected IStateReadWrite ChangeCCDOrJet { get; private set; }
            protected IStateReadWrite TriggerCCDIO { get; private set; }

            private GVisionInitParameters initParameters;

            /// <summary>初始化配置（曝光值/曝光增益/图像文件夹），由 Init 解析 cfgInfo 后保存。</summary>
            private GVisionInitializationConfigParams initConfig = new();

            /// <summary>最近一次随机抽取的模拟图像完整路径（SearchMark 执行时生成）。</summary>
            private string _currentImagePath = string.Empty;
            #endregion

            #region 构造函数

            public VisionSimulatorDriver()
            {
            }

            #endregion

            #region 公有属性

            public string DriverName => DefaultDriverName;

            /// <summary>最近一次随机抽取的模拟图像完整路径，供外部展示或后续流程使用。</summary>
            public string CurrentImagePath => _currentImagePath;

            #endregion

            #region 公有方法

            /// <summary>
            /// 获取飞拍结果。
            /// </summary>
            /// <returns>飞拍结果。</returns>
            private FlyingRst GetFlyingRst()
            {
                return new FlyingRst(new Point2D[0]);
            }

            /// <summary>
            /// 执行一次取图。
            /// </summary>
            private void GrabOne()
            {
                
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
            }

            /// <summary>
            /// 搜索 Mark 模型。
            /// </summary>
            /// <param name="searchMarkParams">搜索参数。</param>
            /// <returns>Mark 搜索结果。</returns>
            private SearchMarkResult SearchMark(SearchMarkParams searchMarkParams)
            {
                //var prms = CreateModelPathParams(searchMarkParams.ModelPath);
                //prms.Add(CreateParam("mmPerPixel", searchMarkParams.mmPerPixel));
                //prms.Add(CreateParam("Score", searchMarkParams.ScriptParameters.MarkModelParameters.Score));


                // 从初始化配置的图像文件夹中随机抽取一张图，拼出完整路径
                _currentImagePath = PickRandomImage(initConfig.folderPath);

                return new SearchMarkResult
                {
                    IsOk = true,
                    Offset = new Point2D(),
                    Angle = 0,
                    ScaleX = 1,
                    ScaleY = 1,
                    PicturePath = _currentImagePath
                };
            }

            /// <summary>
            /// 执行 Blob 搜索。
            /// </summary>
            /// <param name="searchBlobParams">Blob 搜索参数。</param>
            /// <returns>二维检测结果。</returns>
            private TwoDResultBase SearchBlob(SearchBlobParams searchBlobParams)
            {
                var prms = CreateModelPathParams(searchBlobParams.ModelPath);

                TwoDResultBase twoDResultBase = TwoDResultBase.Create(searchBlobParams.ScriptParameters.DetectionPass.PassType);
                twoDResultBase.IsOk = true;
                return twoDResultBase;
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
                return new Point2D();
            }

            /// <summary>
            /// 执行飞拍标定。
            /// </summary>
            /// <param name="searchMarkParams">标定参数。</param>
            private void CalibForFlying(SearchMarkParams searchMarkParams)
            {
                
            }

            /// <summary>
            /// 执行坐标转换。
            /// </summary>
            /// <param name="imagePoint">图像坐标点。</param>
            /// <param name="transformParam">转换参数。</param>
            /// <returns>转换后的物理坐标点。</returns>
            private Point2D CoordinateTransform(Point2D imagePoint, byte[] transformParam)
            {
                return new Point2D(imagePoint.X * 0.011222, imagePoint.Y * 0.011222);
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
                return new ScanCodeResult("");
            }

            #endregion

            #region 受保护方法


            #endregion

            #region 私有方法

            /// <summary>
            /// 从指定文件夹随机挑选一张图片（jpg/jpeg/png/bmp），返回其完整路径。
            /// </summary>
            /// <param name="folderPath">图像文件夹路径。</param>
            /// <returns>图片完整路径；文件夹不存在或无图片时返回空字符串。</returns>
            private static string PickRandomImage(string folderPath)
            {
                if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                {
                    return string.Empty;
                }

                var images = Directory.GetFiles(folderPath, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                                || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                                || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .ToArray();
                if (images.Length == 0)
                {
                    return string.Empty;
                }

                return images[Random.Shared.Next(images.Length)];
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

            #endregion

            #region 接口
            /// <summary>
            /// 使用配置数据初始化视觉驱动。
            /// </summary>
            /// <param name="cfgInfo">配置数据字节数组（GVisionInitializationConfigParams 的 JSON）。</param>
            void IVisionDriver.Init(byte[] cfgInfo)
            {
                // 解析初始化配置（曝光值/曝光增益/图像文件夹）并保存；解析失败时保留默认实例
                initConfig = VisionJson.FromBytes<GVisionInitializationConfigParams>(cfgInfo);
            }

            /// <summary>
            /// 执行指定视觉命令。
            /// </summary>
            /// <param name="cmdID">命令标识。</param>
            /// <param name="param">命令参数。</param>
            /// <returns>命令执行结果。</returns>
            Vision_Cmd_Response_Base IVisionDriver.ExecCmd(string cmdID, Vision_Cmd_Param_Base param)
            {
                switch(cmdID)
                {
                    case VisionCmdIDs.GetFlyingRst:
                        {
                            return GetFlyingRst();
                        }
                    case VisionCmdIDs.GrabOne:
                        {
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
                                return new CoordinateTransformResponse(CoordinateTransform(coordinateTransformparams.ImagePoint, coordinateTransformparams.TransformParam));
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
