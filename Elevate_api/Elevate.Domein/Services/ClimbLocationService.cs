using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Domain.Services;

public class ClimbLocationService(IClimbLocationRepository ClimbLocationRepository) : IClimbLocationService
{
    public List<ClimbLocationResponseContract> GetAllClimbLocations()
    {
        return ClimbLocationRepository.GetAllClimbLocations().Select(f => f.AsModel().AsResponseC()).ToList();
    }

    public ClimbLocationResponseContract? GetClimbLocation(int id)
    {
        var ClimbLocation = ClimbLocationRepository.GetClimbLocation(id);
        return ClimbLocation?.AsModel().AsResponseC();
    }

    public ClimbLocationResponseContract CreateClimbLocation(ClimbLocationRequestContract ClimbLocationRequest)
    {
        var ClimbLocationModel = ClimbLocationRequest.AsModel();
        var ClimbLocationEntity = ClimbLocationModel.AsEntity();
        var createdClimbLocation = ClimbLocationRepository.CreateClimbLocation(ClimbLocationEntity);
        return createdClimbLocation.AsModel().AsResponseC();
    }

    public ClimbLocationResponseContract UpdateClimbLocation(int id, ClimbLocationRequestContract ClimbLocationRequest)
    {
        var existingClimbLocation = ClimbLocationRepository.GetClimbLocation(id);
        if (existingClimbLocation == null)
        {
            throw new KeyNotFoundException($"ClimbLocation with id {id} not found");
        }

        var ClimbLocationModel = ClimbLocationRequest.AsModel();
        var ClimbLocationEntity = ClimbLocationModel.AsEntity();
        ClimbLocationEntity.Id = id;
        var updatedClimbLocation = ClimbLocationRepository.UpdateClimbLocation(ClimbLocationEntity);
        return updatedClimbLocation.AsModel().AsResponseC();
    }

    public void DeleteClimbLocation(int id)
    {
        var existingClimbLocation = ClimbLocationRepository.GetClimbLocation(id);
        if (existingClimbLocation == null)
        {
            throw new KeyNotFoundException($"ClimbLocation with id {id} not found");
        }

        ClimbLocationRepository.DeleteClimbLocation(id);
    }
}
