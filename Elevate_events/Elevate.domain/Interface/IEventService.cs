using System;
using Elevate.api.contracts.Request;
using Elevate.api.contracts.Response;

namespace Elevate.domain.Interface;

public interface IEventService
{
    Task<EventResponseContract> CreateEventAsync(
            EventRequestContract eventRequest);
    Task<EventResponseContract?> GetEventAsync(
        string id);
    Task<IEnumerable<EventResponseContract>> GetAllEventsAsync();
}
