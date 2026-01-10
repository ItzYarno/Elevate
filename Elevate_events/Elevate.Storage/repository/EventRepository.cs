using System;
using Elevate.Storage.Contracts;
using Elevate.Storage.Interface;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace Elevate.Storage.repository;

public class EventRepository(IOptions<EventRepositoryOptions> options) : IEventRepository
{
    public async Task<EventStorageContract> CreateAsync(EventStorageContract eventStorage)
    {
        var itemResponse = await GetCosmosContainer()
             .CreateItemAsync(
                 item: eventStorage,
                 partitionKey: new PartitionKey(eventStorage.id)
             );

        return itemResponse.Resource;
    }

    public async Task<EventStorageContract?> GetAsync(string id)
    {
        var itemResponse = await GetCosmosContainer()
             .ReadItemAsync<EventStorageContract>(
                 id: id,
                 partitionKey: new PartitionKey(id)
             );

        return itemResponse.Resource;
    }

    public async Task<IEnumerable<EventStorageContract>> GetAllAsync()
    {
        var container = GetCosmosContainer();
        var query = new QueryDefinition("SELECT * FROM c");
        var iterator = container.GetItemQueryIterator<EventStorageContract>(query);
        
        var results = new List<EventStorageContract>();
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }
        
        return results;
    }

    private Container GetCosmosContainer()
    {
        var client = new CosmosClient(options.Value.Connectionstring);
        var database = client.GetDatabase(options.Value.DatabaseName);
        var container = database.GetContainer(options.Value.ContainerName);

        if (container is null)
        {
            throw new Exception("Could not obtain cosmos container.");
        }

        return container;
    }
}
