using Elevate.domain.model;

namespace Elevate.api.contracts.Request;

public static class EventRequestContractExtensions
{
    public static EventModel AsModel(this EventRequestContract contract)
    {
        return new EventModel
        {
            Name = contract.Name,
            ClimbLocationId = contract.ClimbLocationId,
            DateTime = contract.DateTime,
            Discription = contract.Discription,
            Duration = contract.Duration
        };
    }
}
