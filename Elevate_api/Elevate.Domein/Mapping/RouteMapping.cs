using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class RouteMapping
{
    public static RouteResponseContract AsResponseC(this RouteModel routeModel)
    {
        return new RouteResponseContract
        {
            Id = routeModel.Id ?? 0,
            Grade = routeModel.Grade.AsResponseC(),
            ClimbLocation = routeModel.ClimbLocation.AsResponseC(),
            Name = routeModel.Name,
            PosX = routeModel.PosX,
            PosY = routeModel.PosY,
            CreateAt = routeModel.CreateAt
        };
    }

    public static Routes AsEntity(this RouteRequestContract routeRequest)
    {
        return new Routes
        {
            GradeId = routeRequest.GradeId,
            ClimbLocationId = routeRequest.ClimbLocationId,
            Name = routeRequest.Name,
            PosX = routeRequest.PosX,
            PosY = routeRequest.PosY,
            CreateAt = routeRequest.CreateAt
        };
    }

    public static RouteModel AsModel(this Routes route)
    {
        return new RouteModel
        {
            Id = route.Id,
            Grade = route.Grade.AsModel(),
            ClimbLocation = route.ClimbLocation.AsModel(),
            Name = route.Name,
            PosX = route.PosX,
            PosY = route.PosY,
            CreateAt = route.CreateAt ?? throw new NullReferenceException()
        };
    }

    public static Routes AsEntity(this RouteModel routeModel)
    {
        return new Routes
        {
            Id = routeModel.Id ?? 0,
            Grade = routeModel.Grade.AsEntity(),
            ClimbLocation = routeModel.ClimbLocation.AsEntity(),
            Name = routeModel.Name,
            PosX = routeModel.PosX,
            PosY = routeModel.PosY,
            CreateAt = routeModel.CreateAt
        };
    }
}
