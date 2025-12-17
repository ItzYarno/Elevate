using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IGradeService
{
    GradeResponseContract CreateGrade(GradeRequestContract gradeRequest);
    GradeResponseContract? GetGrade(int id);
    List<GradeResponseContract> GetAllGrades();
}
