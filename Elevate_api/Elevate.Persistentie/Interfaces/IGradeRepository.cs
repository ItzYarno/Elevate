using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IGradeRepository
{
    Grade GetGrade(int id);
    List<Grade> GetAllGrades();
    Grade CreateGrade(Grade grade);
}
