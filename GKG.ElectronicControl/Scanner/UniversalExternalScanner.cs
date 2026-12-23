using Griffins.ImeIOT.Generic.ElectronicControl;
using System.Text;
using System.Text.Json;

namespace GKG
{
    namespace ElectronicControl
    {
        namespace General
        {
            public class UniversalExternalScanner : IBaseScanner
            {
                public void InitScanner(byte[] initCfg)
                {
                    serialPortCommunicate.Init(initCfg);
                    serialPortCommunicate.Open(500);
                }

                public string Scan()
                {
                    serialPortCommunicate.Write(StringConverter.StringToHexBytes("LON"));
                    byte[] readBytes = null;
                    string codeRet = "";
                    CommandState rtn = serialPortCommunicate.ExecCmd(StringConverter.StringToHexBytes("LON"), 100, StringConverter.StringToHexBytes("$")[0], out readBytes);
                    //serialPortCommunicate.Read(out readBytes);
                    //bool bRtn = serialPortCommunicate.Read(out readBytes);
                    if (rtn == CommandState.csSuccess)
                    {
                        if (readBytes.Length > 0)
                        {
                            string strBytes = Encoding.ASCII.GetString(readBytes);
                            bool bFindFirstFlag = strBytes.Contains("@");
                            bool bFindSecondFlag = strBytes.Contains("$");
                            if (bFindFirstFlag && bFindSecondFlag)
                            {
                                int startIdx = strBytes.IndexOf("@") + 1;
                                int length = strBytes.IndexOf("$") - startIdx;
                                codeRet = strBytes.Substring(startIdx, length);
                                if (codeRet.Length > 0)
                                {
                                    if (codeRet.Contains("ERROR"))
                                    {
                                        throw new Exception();
                                    }
                                }
                                else
                                {
                                    throw new Exception();
                                }
                            }
                        }
                        else
                        {
                            throw new Exception();
                        }
                    }
                    else
                    {
                        throw new Exception();
                    }
                    return codeRet;
                }

                private ICommLinkExecutor serialPortCommunicate = new SerialPortCommunicate();
            }
        }
    }
}