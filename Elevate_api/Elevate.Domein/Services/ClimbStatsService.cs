using System;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Domain.Services;

using Elevate.Domain.Model;

public class ClimbStatsService(IProjectRepository projectRepository) : IClimbStatsService
{
    public ClimbStatsResponsecontract GetFullClimbStats(string userId)
    {
        var grades = projectRepository.GetCompletedProjectGrades(userId);
        
        string mediumLevel = "Onbekend";
        if (grades.Count > 0)
        {
            mediumLevel = grades
                .GroupBy(g => g)
                .OrderByDescending(g => g.Count())
                .First().Key;
        }

        int completedProjects = projectRepository.GetCompletedProjectsCount(userId);
        int allProjectsWithoutFinishedDate = projectRepository.GetAllProjectsCountWithoutFinishedDate(userId);

        return new ClimbStatsResponsecontract
        {
            ClimbLevel = mediumLevel,
            CompletedProjects = completedProjects,
            ActiveProjects = allProjectsWithoutFinishedDate
        };
    }
}
