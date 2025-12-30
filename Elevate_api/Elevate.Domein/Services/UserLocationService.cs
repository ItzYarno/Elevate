using System;
using System.Collections.Generic;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;

using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;

namespace Elevate.Domain.Services;

public class UserLocationService(IUserLocationRepository userLocationRepository) : IUserLocationService
{
    public UserLocationResponseContract CreateUserLocation(UserLocationRequestContract request)
    {
        var entity = new UserLocation
        {
            UserId = request.UserId,
            ClimbLocationId = request.ClimbLocationId,
            Main = request.Main,
            LastVisited = request.LastVisited,
            GradeId = request.GradeId
        };
        var created = userLocationRepository.CreateUserLocation(entity);
        return created.AsResponse();
    }

    public List<UserLocationResponseContract> GetUserLocations(string userId)
    {
        return userLocationRepository.GetUserLocations(userId)
            .Select(x => x.AsResponse())
            .ToList();
    }

    public UserLocationResponseContract? GetUserLocation(int id, string userId)
    {
        var entity = userLocationRepository.GetUserLocation(id);
        if (entity == null || entity.UserId != userId)
            return null;
        return entity.AsResponse();
    }

    public UserLocationResponseContract UpdateUserLocation(int id, UserLocationRequestContract request, string userId)
    {
        var entity = userLocationRepository.GetUserLocation(id);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"UserLocation with id {id} not found or not authorized");
        entity.ClimbLocationId = request.ClimbLocationId;
        entity.Main = request.Main;
        entity.LastVisited = request.LastVisited;
        entity.GradeId = request.GradeId;
        var updated = userLocationRepository.UpdateUserLocation(entity);
        return updated.AsResponse();
    }

    public void DeleteUserLocation(int id, string userId)
    {
        var entity = userLocationRepository.GetUserLocation(id);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"UserLocation with id {id} not found or not authorized");
        userLocationRepository.DeleteUserLocation(id);
    }

    // Mapping moved to UserLocationMapping extension
}
