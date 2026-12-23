using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using AvaloniaVisionControl;
using GF_Gereric;

namespace GKG.Vision
{
    internal partial class VisionRecipeParameterEditorView : UserControl, IVisionDriverParameterEditorView
    {
        private VisionDriverParameterEditorViewModelBase? _viewModel;
        private CtlOnlyShowImage? _imageControl;
        private IReadOnlyList<ROIBase> _displayedBlobRois = Array.Empty<ROIBase>();

        /// <summary>
        /// 初始化配方参数编辑视图。
        /// </summary>
        public VisionRecipeParameterEditorView()
        {
            AvaloniaXamlLoader.Load(this);
            this.FindControl<Button>("ApplyButton")!.Click += ApplyButton_Click;
            this.FindControl<Button>("LoadPreviewButton")!.Click += LoadPreviewButton_Click;
            _imageControl = this.FindControl<CtlOnlyShowImage>("RecipeImageControl");
        }

        public event EventHandler? AfterModify;

        public object ViewObject => this;

        /// <summary>
        /// 设置当前视图绑定的视图模型。
        /// </summary>
        /// <param name="viewModel">参数编辑视图模型。</param>
        public void SetViewModel(VisionDriverParameterEditorViewModelBase viewModel)
        {
            _viewModel = viewModel;
            DataContext = viewModel;
        }

        /// <summary>
        /// 设置待编辑的配置数据。
        /// </summary>
        /// <param name="data">配置数据字节数组。</param>
        public void SetData(byte[] data)
        {
            _viewModel?.SetData(data);
            LoadBlobRois();
        }

        /// <summary>
        /// 获取当前编辑后的配置数据。
        /// </summary>
        /// <returns>配置数据字节数组。</returns>
        public byte[] GetData()
        {
            SaveBlobRois();
            if (_viewModel != null && !_viewModel.TryApply())
                throw new InvalidOperationException("CalibrationId 未配置，不能保存为可运行配方。");
            return _viewModel?.GetData() ?? Array.Empty<byte>();
        }

        /// <summary>
        /// 处理应用按钮点击并提交修改。
        /// </summary>
        /// <param name="sender">事件发送者。</param>
        /// <param name="e">路由事件参数。</param>
        private void ApplyButton_Click(object? sender, RoutedEventArgs e)
        {
            SaveBlobRois();
            if (_viewModel != null && _viewModel.TryApply())
            {
                AfterModify?.Invoke(this, EventArgs.Empty);
            }
        }

        private async void LoadPreviewButton_Click(object? sender, RoutedEventArgs e)
        {
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel?.StorageProvider == null) return;
            IReadOnlyList<IStorageFile> files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                AllowMultiple = false,
                Title = "选择预览图像",
                FileTypeFilter = new List<FilePickerFileType>
                {
                    new FilePickerFileType("图像") { Patterns = new[] { "*.bmp", "*.png", "*.jpg", "*.jpeg", "*.tif", "*.tiff" } }
                }
            });
            string? path = files.FirstOrDefault()?.TryGetLocalPath();
            if (string.IsNullOrWhiteSpace(path) || _imageControl == null) return;
            Bitmap? bitmap = null;
            try
            {
                bitmap = new Bitmap(path);
                if (_imageControl.ShowImage(new ReceiveBitmapEventArgs(0, bitmap)) == 0)
                    bitmap = null;
            }
            finally
            {
                bitmap?.Dispose();
            }
        }

        private void LoadBlobRois()
        {
            if (_imageControl == null || _viewModel is not VisionRecipeParameterEditorViewModel model) return;
            _displayedBlobRois = model.GetBlobRois().ToList();
            var elements = new List<PaintElement>();
            foreach (ROIBase roi in _displayedBlobRois)
            {
                switch (roi)
                {
                    case ROIRect rect when Math.Abs(rect.Angle) < 1e-9:
                        elements.Add(NewElement(PaintElementType.Rectangle, new[]
                        {
                            rect.LeftTopPoint.X, rect.LeftTopPoint.Y,
                            rect.RightBottomPoint.X, rect.RightBottomPoint.Y
                        }, true));
                        break;
                    case ROIRect rect:
                        elements.Add(NewElement(PaintElementType.Polygon, RotatedRectanglePoints(rect), false));
                        break;
                    case ROICircle circle:
                        elements.Add(NewElement(PaintElementType.Circle, new[]
                        {
                            circle.CircleCenter.X, circle.CircleCenter.Y,
                            circle.CircleCenter.X + circle.Radius, circle.CircleCenter.Y
                        }, true));
                        break;
                    case ROIPolygon polygon:
                        elements.Add(NewElement(PaintElementType.Polygon,
                            polygon.VertexPoints.SelectMany(point => new[] { point.X, point.Y }), true));
                        break;
                }
            }
            _imageControl.SetPaintElements(elements);
            _imageControl.CtlShowPaintStatus = ImageElementCtlStatus.ShowAll;
            _imageControl.ReFresh();
        }

        private void SaveBlobRois()
        {
            if (_imageControl == null || _viewModel is not VisionRecipeParameterEditorViewModel model) return;
            IReadOnlyList<PaintElement> elements = _imageControl.GetPaintElementsSnapshot();
            var rois = new List<ROIBase>();
            for (int index = 0; index < elements.Count; index++)
            {
                PaintElement element = elements[index];
                ROIRect? rotated = !element.IsEditable ? _displayedBlobRois.OfType<ROIRect>()
                    .FirstOrDefault(rect => Math.Abs(rect.Angle) >= 1e-9 && RotatedRectanglePoints(rect).SequenceEqual(element.Pts)) : null;
                if (rotated != null)
                {
                    rois.Add(rotated);
                    continue;
                }
                if (element.Type == PaintElementType.Rectangle && element.Pts.Count >= 4)
                {
                    rois.Add(new ROIRect
                    {
                        LeftTopPoint = NewPoint(Math.Min(element.Pts[0], element.Pts[2]), Math.Min(element.Pts[1], element.Pts[3])),
                        RightBottomPoint = NewPoint(Math.Max(element.Pts[0], element.Pts[2]), Math.Max(element.Pts[1], element.Pts[3])),
                        Angle = 0
                    });
                }
                else if (element.Type == PaintElementType.Circle && element.Pts.Count >= 4)
                {
                    double dx = element.Pts[2] - element.Pts[0];
                    double dy = element.Pts[3] - element.Pts[1];
                    rois.Add(new ROICircle
                    {
                        CircleCenter = NewPoint(element.Pts[0], element.Pts[1]),
                        Radius = Math.Sqrt(dx * dx + dy * dy)
                    });
                }
                else if (element.Type == PaintElementType.Polygon && element.Pts.Count >= 6)
                {
                    var polygon = new ROIPolygon();
                    for (int pointIndex = 0; pointIndex + 1 < element.Pts.Count; pointIndex += 2)
                        polygon.VertexPoints.Add(NewPoint(element.Pts[pointIndex], element.Pts[pointIndex + 1]));
                    rois.Add(polygon);
                }
            }
            model.SetBlobRois(rois);
            _displayedBlobRois = rois;
        }

        private static PaintElement NewElement(PaintElementType type, IEnumerable<double> points, bool editable)
        {
            return new PaintElement
            {
                Type = type,
                Pts = points.ToList(),
                Color = Colors.Lime,
                LineWidth = 2,
                IsEditable = editable,
                Visible = true
            };
        }

        private static IEnumerable<double> RotatedRectanglePoints(ROIRect rect)
        {
            double left = Math.Min(rect.LeftTopPoint.X, rect.RightBottomPoint.X);
            double right = Math.Max(rect.LeftTopPoint.X, rect.RightBottomPoint.X);
            double top = Math.Min(rect.LeftTopPoint.Y, rect.RightBottomPoint.Y);
            double bottom = Math.Max(rect.LeftTopPoint.Y, rect.RightBottomPoint.Y);
            double centerX = (left + right) / 2;
            double centerY = (top + bottom) / 2;
            double radians = rect.Angle * Math.PI / 180;
            foreach ((double x, double y) in new[] { (left, top), (right, top), (right, bottom), (left, bottom) })
            {
                double dx = x - centerX;
                double dy = y - centerY;
                yield return centerX + dx * Math.Cos(radians) - dy * Math.Sin(radians);
                yield return centerY + dx * Math.Sin(radians) + dy * Math.Cos(radians);
            }
        }

        private static Point2D NewPoint(double x, double y)
        {
            return new Point2D { X = x, Y = y };
        }
    }
}
