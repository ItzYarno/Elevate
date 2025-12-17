using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;

namespace Elevate.Domain.Services;

public class GradeService(IGradeRepository gradeRepository) : IGradeService
{

    public List<GradeResponseContract> GetAllGrades()
    {
        return gradeRepository.GetAllGrades().Select(f => f.AsModel().AsResponseC()).ToList();
    }

    public GradeResponseContract? GetGrade(int id)
    {
        var grade = gradeRepository.GetGrade(id);
        return grade?.AsModel().AsResponseC();
    }

    public GradeResponseContract CreateGrade(GradeRequestContract gradeRequest)
    {
        var gradeModel = gradeRequest.AsModel();
        var gradeEntity = gradeModel.AsEntity();
        var createdGrade = gradeRepository.CreateGrade(gradeEntity);
        return createdGrade.AsModel().AsResponseC();
    }
}
