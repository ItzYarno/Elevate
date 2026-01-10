using Elevate.domain.model;
using Elevate.Storage.Contracts;

namespace Elevate.domain.Mapping;

public static class EventStorageContractExtensions
{
    public static EventModel AsModel(this EventStorageContract contract)
    {
        return new EventModel
        {
            Id = contract.id,
            Name = contract.name,
            ClimbLocationId = contract.climbLocationId,
            DateTime = contract.dateTime,
            Discription = contract.discription,
            Duration = contract.duration
        };
    }
}
