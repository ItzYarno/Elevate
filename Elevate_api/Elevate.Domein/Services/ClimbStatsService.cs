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
        var gradesWithStatus = projectRepository.GetAllProjectGradesWithCompletionStatus(userId);
        
        string mediumLevel = "Onbekend";
        if (gradesWithStatus.Count > 0)
        {
            // Bereken gewogen score per grade: completed projects = 2 punten, active projects = 1 punt
            var gradeScores = gradesWithStatus
                .Select(g => new
                {
                    Grade = g.Key,
                    Score = g.Value.Sum(isCompleted => isCompleted ? 2.0 : 1.0)
                })
                .OrderByDescending(g => g.Score)
                .ToList();

            if (gradeScores.Any())
            {
                mediumLevel = gradeScores.First().Grade;
            }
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
