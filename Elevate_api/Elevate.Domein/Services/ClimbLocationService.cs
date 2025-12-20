using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Domain.Services;

public class ClimbLocationService(IClimbLocationRepository climbLocationRepository) : IClimbLocationService
{
    public List<ClimbLocationResponseContract> GetAllClimbLocations()
    {
        return climbLocationRepository.GetAllClimbLocations().Select(f => f.AsModel().AsResponseC()).ToList();
    }

    public ClimbLocationResponseContract? GetClimbLocation(int id)
    {
        var climbLocation = climbLocationRepository.GetClimbLocation(id);
        return climbLocation?.AsModel().AsResponseC();
    }

    public ClimbLocationResponseContract CreateClimbLocation(ClimbLocationRequestContract climbLocationRequest)
    {
        var climbLocationModel = climbLocationRequest.AsModel();
        var climbLocationEntity = climbLocationModel.AsEntity();
        var createdClimbLocation = climbLocationRepository.CreateClimbLocation(climbLocationEntity);
        return createdClimbLocation.AsModel().AsResponseC();
    }

    public ClimbLocationResponseContract UpdateClimbLocation(int id, ClimbLocationRequestContract climbLocationRequest)
    {
        var existingClimbLocation = climbLocationRepository.GetClimbLocation(id);
        if (existingClimbLocation == null)
        {
            throw new KeyNotFoundException($"ClimbLocation with id {id} not found");
        }

        var climbLocationModel = climbLocationRequest.AsModel();
        var climbLocationEntity = climbLocationModel.AsEntity();
        var updatedClimbLocation = climbLocationRepository.UpdateClimbLocation(id, climbLocationEntity);
        return updatedClimbLocation.AsModel().AsResponseC();
    }

    public void DeleteClimbLocation(int id)
    {
        var existingClimbLocation = climbLocationRepository.GetClimbLocation(id);
        if (existingClimbLocation == null)
        {
            throw new KeyNotFoundException($"ClimbLocation with id {id} not found");
        }

        climbLocationRepository.DeleteClimbLocation(id);
    }
}
