using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class RouteMapping
{
    public static RouteResponseContract AsResponseC(this RouteModel RouteModel)
    {
        return new RouteResponseContract
        {
            Id = RouteModel.Id ?? 0,
            Grade = RouteModel.Grade.AsResponseC(),
            ClimbLocation = RouteModel.ClimbLocation.AsResponseC(),
            Name = RouteModel.Name,
            PosX = RouteModel.PosX,
            PosY = RouteModel.PosY,
            CreateAt = RouteModel.CreateAt
        };
    }

    public static Routes AsEntity(this RouteRequestContract RouteRequest)
    {
        return new Routes
        {
            GradeId = RouteRequest.GradeId,
            ClimbLocationId = RouteRequest.ClimbLocationId,
            Name = RouteRequest.Name,
            PosX = RouteRequest.PosX,
            PosY = RouteRequest.PosY,
            CreateAt = RouteRequest.CreateAt
        };
    }

    public static RouteModel AsModel(this Routes Route)
    {
        return new RouteModel
        {
            Id = Route.Id,
            Grade = Route.Grade.AsModel(),
            ClimbLocation = Route.ClimbLocation.AsModel(),
            Name = Route.Name,
            PosX = Route.PosX,
            PosY = Route.PosY,
            CreateAt = Route.CreateAt ?? throw new NullReferenceException()
        };
    }

    public static Routes AsEntity(this RouteModel RouteModel)
    {
        return new Routes
        {
            Id = RouteModel.Id ?? 0,
            Grade = RouteModel.Grade.AsEntity(),
            ClimbLocation = RouteModel.ClimbLocation.AsEntity(),
            Name = RouteModel.Name,
            PosX = RouteModel.PosX,
            PosY = RouteModel.PosY,
            CreateAt = RouteModel.CreateAt
        };
    }
}
