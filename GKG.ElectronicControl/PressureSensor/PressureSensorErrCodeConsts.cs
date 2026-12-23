namespace GKG
{
    namespace ElectronicControl
    {
        namespace General
        {
            /// <summary>
            /// 压力传感对象错误码（参照 MeasureHeightErrCodeConsts）。
            /// </summary>
            public static class PressureSensorErrCodeConsts
            {
                /// <summary>未初始化。</summary>
                public const int NotInit = -1100;

                /// <summary>写串口失败。</summary>
                public const int WriteFail = -1101;

                /// <summary>读串口失败。</summary>
                public const int ReadFail = -1102;

                /// <summary>未初始化文本。</summary>
                public const string NotInitText = "压力传感器未初始化";

                /// <summary>写失败文本。</summary>
                public const string WriteFailText = "压力传感器写串口失败";

                /// <summary>读失败文本。</summary>
                public const string ReadFailText = "压力传感器读串口失败";
            }
        }
    }
}
