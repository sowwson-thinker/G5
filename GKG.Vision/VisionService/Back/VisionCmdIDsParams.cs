using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.Vision;

namespace GKG.Vision
{
    public static class VisionCmdIDs
    {
        public const string GetCameraCatalog = nameof(GetCameraCatalog);
        public const string OpenCameraByUser = nameof(OpenCameraByUser);
        public const string CloseCameraSession = nameof(CloseCameraSession);
        public const string GetCameraParameters = nameof(GetCameraParameters);
        public const string SetExposure = nameof(SetExposure);
        public const string GetFlyingRst = nameof(GetFlyingRst);
        public const string GrabOne = nameof(GrabOne);
        public const string CreateModel = nameof(CreateModel);
        public const string SearchMark = nameof(SearchMark);
        public const string SearchBlob = nameof(SearchBlob);
        public const string CalibrateFor9Pt = nameof(CalibrateFor9Pt);
        public const string CalibForFlying = nameof(CalibForFlying);
        public const string CoordinateTransform = nameof(CoordinateTransform);
        public const string ScanCode = nameof(ScanCode);
        public const string SetIOInstance = nameof(SetIOInstance);
    }
}
