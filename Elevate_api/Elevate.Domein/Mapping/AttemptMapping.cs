using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class AttemptMapping
{
    public static AttemptResponseContract AsResponseC(this AttemptModel attemptModel)
    {
        return new AttemptResponseContract
        {
            Id = attemptModel.Id ?? 0,
            ProjectId = attemptModel.ProjectId,
            SessionId = attemptModel.SessionId,
            Results = attemptModel.Results.ToString(),
            AttemptNumber = attemptModel.AttemptNumber,
            Project = attemptModel.Project.AsResponseC(),
            Session = attemptModel.Session?.AsResponseC()
                ,
            AttemptDate = attemptModel.AttemptDate
        };
    }

    public static Attempt AsEntity(this AttemptRequestContract attemptRequest)
    {
        return new Attempt
        {
            ProjectId = attemptRequest.ProjectId,
            SessionId = attemptRequest.SessionId,
            Results = Enum.Parse<Results>(attemptRequest.Results),
            AttemptNumber = attemptRequest.AttemptNumber,
            AttemptDate = attemptRequest.AttemptDate
        };
    }

    public static AttemptModel AsModel(this Attempt attempt)
    {
        return new AttemptModel
        {
            Id = attempt.Id,
            ProjectId = attempt.ProjectId,
            SessionId = attempt.SessionId,
            Results = attempt.Results,
            AttemptNumber = attempt.AttemptNumber,
            Project = attempt.Project.AsModel(),
            Session = attempt.Session?.AsModel(),
            AttemptDate = attempt.AttemptDate
        };
    }

    public static Attempt AsEntity(this AttemptModel attemptModel)
    {
        return new Attempt
        {
            Id = attemptModel.Id ?? 0,
            ProjectId = attemptModel.ProjectId,
            SessionId = attemptModel.SessionId,
            Results = attemptModel.Results,
            AttemptNumber = attemptModel.AttemptNumber
                ,
            AttemptDate = attemptModel.AttemptDate
        };
    }
}
