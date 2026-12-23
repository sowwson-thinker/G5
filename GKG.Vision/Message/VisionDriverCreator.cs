using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.Vision;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GKG.Vision
{
    public static class VisionDriverCreator
    {
        public static IVisionDriver CreateVisionDriver(VisionID visionID, string visionMissingMsg, string responseMissingMsg, string unavailableMsg)
        {
            if (visionID.ToString() == Guid.Empty.ToString())
                throw new InvalidOperationException(visionMissingMsg);

            VisionDriverRequestInfo request = new VisionDriverRequestInfo(visionID);

            var visionDriverResponses = ServerInnerInfoSender.SendMutualInfo(VisionDriverRequestInfo.InfoKindID, request);
            if (visionDriverResponses == null || visionDriverResponses.Count == 0)
                throw new InvalidOperationException(responseMissingMsg);

            VisionDriverResponseInfo robotDriverResponse = visionDriverResponses[0].Response as VisionDriverResponseInfo;
            if (robotDriverResponse?.VisionDriver == null)
                throw new InvalidOperationException(unavailableMsg);

            return robotDriverResponse.VisionDriver;
        }
    }
}
