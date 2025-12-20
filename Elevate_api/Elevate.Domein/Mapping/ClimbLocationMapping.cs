using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class ClimbLocationMapping
{
    public static ClimbLocationResponseContract AsResponseC(this ClimbLocationModel climbLocationModel)
    {
        return new ClimbLocationResponseContract
        {
            Id = climbLocationModel.Id ?? 0,
            Name = climbLocationModel.Name,
            Adres = climbLocationModel.Adres,
            Type = climbLocationModel.Type
        };
    }

    public static ClimbLocationModel AsModel(this ClimbLocationRequestContract climbLocationRequest)
    {
        return new ClimbLocationModel
        {
            Name = climbLocationRequest.Name,
            Adres = climbLocationRequest.Adres,
            Type = climbLocationRequest.Type
        };
    }

    public static ClimbLocationModel AsModel(this ClimbLocation climbLocation)
    {
        return new ClimbLocationModel
        {
            Id = climbLocation.Id,
            Name = climbLocation.Name,
            Adres = climbLocation.Address,
            Type = climbLocation.Type
        };
    }

    public static ClimbLocation AsEntity(this ClimbLocationModel climbLocationModel)
    {
        return new ClimbLocation
        {
            Id = climbLocationModel.Id ?? 0,
            Name = climbLocationModel.Name,
            Address = climbLocationModel.Adres,
            Type = climbLocationModel.Type
        };
    }
}
