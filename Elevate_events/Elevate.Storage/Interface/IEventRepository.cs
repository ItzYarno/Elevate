using System;
using Elevate.Storage.Contracts;

namespace Elevate.Storage.Interface;

public interface IEventRepository
{
    Task<EventStorageContract> CreateAsync(EventStorageContract eventStorage);
    Task<EventStorageContract?> GetAsync(string id);
    Task<IEnumerable<EventStorageContract>> GetAllAsync();
}
