using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class SessionMapping
{
    public static SessionResponseContract AsResponseC(this SessionModel sessionModel)
    {
        return new SessionResponseContract
        {
            Id = sessionModel.Id ?? 0,
            StartSession = sessionModel.StartSession,
            EndSession = sessionModel.EndSession,
            UserId = sessionModel.UserId,
            ClimbLocationId = sessionModel.ClimbLocationId,
            IsActive = sessionModel.IsActive,
            ClimbLocation = sessionModel.ClimbLocation.AsResponseC()
        };
    }

    public static Session AsEntity(this SessionRequestContract sessionRequest)
    {
        return new Session
        {
            UserId = sessionRequest.UserId,
            ClimbLocationId = sessionRequest.ClimbLocationId,
            StartSession = sessionRequest.StartSession ?? DateTime.UtcNow,
            EndSession = sessionRequest.EndSession,
            IsActive = sessionRequest.IsActive
        };
    }

    public static SessionModel AsModel(this Session session)
    {
        return new SessionModel
        {
            Id = session.Id,
            StartSession = session.StartSession,
            EndSession = session.EndSession,
            UserId = session.UserId,
            ClimbLocationId = session.ClimbLocationId,
            IsActive = session.IsActive,
            ClimbLocation = session.ClimbLocation.AsModel()
        };
    }

    public static Session AsEntity(this SessionModel sessionModel)
    {
        return new Session
        {
            Id = sessionModel.Id ?? 0,
            StartSession = sessionModel.StartSession,
            EndSession = sessionModel.EndSession,
            UserId = sessionModel.UserId,
            ClimbLocationId = sessionModel.ClimbLocationId,
            IsActive = sessionModel.IsActive
        };
    }
}
