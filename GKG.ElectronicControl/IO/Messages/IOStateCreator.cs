using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.PF.Server;

namespace GKG.ElectronicControl
{
    public static class IOStateCreator
    {
        public static Dictionary<Guid, IStateReadWrite> CreateIOStatesByID(List<Guid> guids, string ioStatesMissingMsg, string responseMissingMsg, string unavailableMsg)
        {
            if (guids == null || guids.Count == 0)
                throw new InvalidOperationException(ioStatesMissingMsg);

            StateIOInstancesByIdsRequest request = new StateIOInstancesByIdsRequest(guids);

            var visionDriverResponses = ServerInnerInfoSender.SendMutualInfo(StateIOInstancesByIdsRequest.InfoKindID, request);
            if (visionDriverResponses == null || visionDriverResponses.Count == 0)
                throw new InvalidOperationException(responseMissingMsg);

            StateIOInstancesByIdsResponse robotDriverResponse = visionDriverResponses[0].Response as StateIOInstancesByIdsResponse;
            if (robotDriverResponse?.StateIOInstances == null)
                throw new InvalidOperationException(unavailableMsg);

            return robotDriverResponse.StateIOInstances;
        }
    }
}
