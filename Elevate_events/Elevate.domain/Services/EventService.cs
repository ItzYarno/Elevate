using System;
using Elevate.api.contracts.Request;
using Elevate.api.contracts.Response;
using Elevate.domain.Interface;
using Elevate.domain.Mapping;
using Elevate.Storage.Interface;

namespace Elevate.domain.Services;

public class EventService(IEventRepository eventRepository) : IEventService
{
    public async Task<EventResponseContract> CreateEventAsync(EventRequestContract eventRequest)
    {
        var eventModel = eventRequest.AsModel();

        // Store data
        var eventRecord = eventModel.AsRecord();
        var createdEventRecord = await eventRepository
            .CreateAsync(eventRecord);
        eventModel = createdEventRecord.AsModel();

        // Map to contract and return
        return eventModel.AsResponseContract();
    }

    public async Task<EventResponseContract?> GetEventAsync(string id)
    {
        var eventRecord = await eventRepository.GetAsync(id);
        return eventRecord?.AsModel().AsResponseContract();
    }

    public async Task<IEnumerable<EventResponseContract>> GetAllEventsAsync()
    {
        var eventRecords = await eventRepository.GetAllAsync();
        return eventRecords.Select(e => e.AsModel().AsResponseContract());
    }
}
