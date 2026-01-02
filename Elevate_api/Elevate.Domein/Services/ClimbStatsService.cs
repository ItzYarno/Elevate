using System;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;

namespace Elevate.Domain.Services;

using Elevate.Domain.Model;

public class ClimbStatsService(IAttemptService attemptService) : IClimbStatsService
{
    public ClimbStatsResponsecontract GetFullClimbStats(string userId)
    {
        var attempts = attemptService.GetAllAttempts(userId);
        var geslaagdeAttempts = attempts.Where(a => a.Results == "Finished" || a.Results == "Flash" || a.Results == "OnSight").ToList();
        var grades = geslaagdeAttempts.Select(a => a.Project.Route.Grade.Name).ToList();
        string mediumLevel = "Onbekend";
        if (grades.Count > 0)
        {
            mediumLevel = grades
                .GroupBy(g => g)
                .OrderByDescending(g => g.Count())
                .First().Key;
        }

        int completedProjects = geslaagdeAttempts
            .Select(a => a.ProjectId)
            .Distinct()
            .Count();

        int activeProjects = attempts
            .Where(a => a.Project.DateFinished == null)
            .Select(a => a.ProjectId)
            .Distinct()
            .Count();

        return new ClimbStatsResponsecontract
        {
            ClimbLevel = mediumLevel,
            CompletedProjects = completedProjects,
            ActiveProjects = activeProjects
        };
    }
}
