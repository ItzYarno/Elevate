using Elevate.api.contracts.Response;
using Elevate.domain.model;
using Elevate.Storage.Contracts;

namespace Elevate.domain.Mapping;

public static class EventModelExtensions
{
    public static EventStorageContract AsRecord(this EventModel model)
    {
        return new EventStorageContract(
            id: model.Id ?? Guid.NewGuid().ToString(),
            name: model.Name,
            climbLocationId: model.ClimbLocationId,
            dateTime: model.DateTime,
            discription: model.Discription,
            duration: model.Duration
        );
    }

    public static EventResponseContract AsResponseContract(this EventModel model)
    {
        return new EventResponseContract(
            Id: model.Id ?? string.Empty,
            Name: model.Name,
            ClimbLocationId: model.ClimbLocationId,
            DateTime: model.DateTime,
            Discription: model.Discription,
            Duration: model.Duration
        );
    }
}
