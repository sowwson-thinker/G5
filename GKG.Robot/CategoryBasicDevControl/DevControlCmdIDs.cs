using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Robot
{
    public static class DevControlCmdIDs
    {
        #region 单轴
        public const string SingleAxisGoHome = nameof(SingleAxisGoHome);
        public const string SingleAxisAbsoluteMove = nameof(SingleAxisAbsoluteMove);
        public const string SingleAxisRelativeMove = nameof(SingleAxisRelativeMove);
        public const string SingleAxisStop = nameof(SingleAxisStop);
        public const string SingleAxisVelocityMove = nameof(SingleAxisVelocityMove);
        #endregion

        #region 多轴
        public const string ThreeAxisCircularInterpolation = nameof(ThreeAxisCircularInterpolation);
        public const string ThreeAxisLinearInterpolation = nameof(ThreeAxisLinearInterpolation);
        public const string TwoAxisCircularInterpolation = nameof(TwoAxisCircularInterpolation);
        public const string TwoAxisLinearInterpolation = nameof(TwoAxisLinearInterpolation);
        #endregion

        #region 视觉
        public const string SearchMark = nameof(SearchMark);
        public const string CalibForFlying = nameof(CalibForFlying);
        public const string CalibrateFor9Pt = nameof(CalibrateFor9Pt);
        public const string CoordinateTransform = nameof(CoordinateTransform);
        public const string CreateModel = nameof(CreateModel);
        public const string GetFlyingRst = nameof(GetFlyingRst);
        public const string GrabOne = nameof(GrabOne);
        public const string ScanCode = nameof(ScanCode);
        public const string SearchBlob = nameof(SearchBlob);
        public const string SetIOInstance = nameof(SetIOInstance);
        #endregion

        #region IO
        public const string SetIOOutput = nameof(SetIOOutput);
        public const string GetIOInput = nameof(GetIOInput);
        public const string WaitIOInput = nameof(WaitIOInput);
        #endregion

        #region RFID
        public const string ConnectRFID = nameof(ConnectRFID);
        public const string ReadRFID = nameof(ReadRFID);
        public const string WriteRFID = nameof(WriteRFID);
        #endregion
    }
}
