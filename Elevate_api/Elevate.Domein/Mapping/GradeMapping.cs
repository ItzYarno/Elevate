using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class GradeMapping
{
    public static GradeResponseContract AsResponseC(this GradeModel GradeModel)
    {
        return new GradeResponseContract
        {
            Id = GradeModel.Id ?? 0,
            Name = GradeModel.Name,
            Color = GradeModel.Color
        };
    }

    public static GradeModel AsModel(this GradeRequestContract GradeRequest)
    {
        return new GradeModel
        {
            Name = GradeRequest.Name,
            Color = GradeRequest.Color
        };
    }

    public static GradeModel AsModel(this Grade Grade)
    {
        return new GradeModel
        {
            Id = Grade.Id,
            Name = Grade.Name,
            Color = Grade.Color
        };
    }

    public static Grade AsEntity(this GradeModel GradeModel)
    {
        return new Grade
        {
            Id = GradeModel.Id ?? 0,
            Name = GradeModel.Name,
            Color = GradeModel.Color
        };
    }
}
