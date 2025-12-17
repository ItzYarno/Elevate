using System;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Persistentie.Repositorys;

public class GradeRepository(ElevateContext dbContext) : IGradeRepository
{
    public Grade CreateGrade(Grade grade)
    {
        dbContext.Grade.Add(grade);
        dbContext.SaveChanges();
        return grade;
    }

    public List<Grade> GetAllGrades()
    {
        return dbContext.Grade.ToList();
    }

    public Grade? GetGrade(int id)
    {
        return dbContext.Grade.FirstOrDefault(g => g.Id == id);
    }
}
