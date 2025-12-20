using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class ProjectMapping
{
    public static ProjectResponseContract AsResponseC(this ProjectModel projectModel)
    {
        return new ProjectResponseContract
        {
            Id = projectModel.Id ?? 0,
            DateStarted = projectModel.DateStarted,
            DateFinished = projectModel.DateFinished,
            UserId = projectModel.UserId,
            RouteId = projectModel.RouteId,
            User = projectModel.User.AsResponseC(),
            Route = projectModel.Route.AsResponseC()
        };
    }

    public static Project AsEntity(this ProjectRequestContract projectRequest)
    {
        return new Project
        {
            UserId = projectRequest.UserId,
            RouteId = projectRequest.RouteId,
            DateStarted = projectRequest.DateStarted ?? DateTime.Now,
            DateFinished = projectRequest.DateFinished
        };
    }

    public static ProjectModel AsModel(this Project project)
    {
        return new ProjectModel
        {
            Id = project.Id,
            DateStarted = project.DateStarted,
            DateFinished = project.DateFinished,
            UserId = project.UserId,
            RouteId = project.RouteId,
            User = project.User.AsModel(),
            Route = project.Route.AsModel()
        };
    }

    public static Project AsEntity(this ProjectModel projectModel)
    {
        return new Project
        {
            Id = projectModel.Id ?? 0,
            DateStarted = projectModel.DateStarted,
            DateFinished = projectModel.DateFinished,
            UserId = projectModel.UserId,
            RouteId = projectModel.RouteId,
            User = projectModel.User.AsEntity(),
            Route = projectModel.Route.AsEntity()
        };
    }
}
