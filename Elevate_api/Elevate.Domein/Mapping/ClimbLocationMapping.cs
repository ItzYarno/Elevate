using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class ClimbLocationMapping
{
    public static ClimbLocationResponseContract AsResponseC(this ClimbLocationModel ClimbLocationModel)
    {
        return new ClimbLocationResponseContract
        {
            Id = ClimbLocationModel.Id ?? 0,
            Name = ClimbLocationModel.Name,
            Adres = ClimbLocationModel.Adres,
            Type = ClimbLocationModel.Type
        };
    }

    public static ClimbLocationModel AsModel(this ClimbLocationRequestContract ClimbLocationRequest)
    {
        return new ClimbLocationModel
        {
            Name = ClimbLocationRequest.Name,
            Adres = ClimbLocationRequest.Adres,
            Type = ClimbLocationRequest.Type
        };
    }

    public static ClimbLocationModel AsModel(this ClimbLocation ClimbLocation)
    {
        return new ClimbLocationModel
        {
            Id = ClimbLocation.Id,
            Name = ClimbLocation.Name,
            Adres = ClimbLocation.Address,
            Type = ClimbLocation.Type
        };
    }

    public static ClimbLocation AsEntity(this ClimbLocationModel ClimbLocationModel)
    {
        return new ClimbLocation
        {
            Id = ClimbLocationModel.Id ?? 0,
            Name = ClimbLocationModel.Name,
            Address = ClimbLocationModel.Adres,
            Type = ClimbLocationModel.Type
        };
    }
}
