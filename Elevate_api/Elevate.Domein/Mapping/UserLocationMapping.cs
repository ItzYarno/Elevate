using Elevate.Persistentie.Entities;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Models;

namespace Elevate.Domain.Mapping;

public static class UserLocationMapping
{
    public static UserLocationResponseContract AsResponse(this UserLocation entity)
    {
        return new UserLocationResponseContract
        {
            Id = entity.Id,
            UserId = entity.UserId,
            ClimbLocationId = entity.ClimbLocationId,
            Main = entity.Main,
            LastVisited = entity.LastVisited,
            GradeId = entity.GradeId,
            ClimbLocation = entity.ClimbLocation.AsModel().AsResponseC(),
            Grade = entity.Grade.AsModel().AsResponseC()
        };
    }

    public static UserLocationModel AsModel(this UserLocation entity)
    {
        return new UserLocationModel
        {
            Id = entity.Id,
            UserId = entity.UserId,
            ClimbLocationId = entity.ClimbLocationId,
            Main = entity.Main,
            LastVisited = entity.LastVisited,
            GradeId = entity.GradeId,
            ClimbLocation = entity.ClimbLocation.AsModel(),
            Grade = entity.Grade.AsModel()
        };
    }

    public static UserLocation AsEntity(this UserLocationModel model)
    {
        return new UserLocation
        {
            Id = model.Id,
            UserId = model.UserId,
            ClimbLocationId = model.ClimbLocationId,
            Main = model.Main,
            LastVisited = model.LastVisited,
            GradeId = model.GradeId,
            ClimbLocation = model.ClimbLocation.AsEntity(),
            Grade = model.Grade.AsEntity()
        };
    }

    public static UserLocation AsEntity(this UserLocationRequestContract contract)
    {
        return new UserLocation
        {
            UserId = contract.UserId,
            ClimbLocationId = contract.ClimbLocationId,
            Main = contract.Main,
            LastVisited = contract.LastVisited,
            GradeId = contract.GradeId
        };
    }

    public static UserLocationModel AsModel(this UserLocationRequestContract contract)
    {
        return new UserLocationModel
        {
            UserId = contract.UserId,
            ClimbLocationId = contract.ClimbLocationId,
            Main = contract.Main,
            LastVisited = contract.LastVisited,
            GradeId = contract.GradeId
        };
    }
}
