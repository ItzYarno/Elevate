using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Repositorys;

public class ProjectRepository(ElevateContext dbContext) : IProjectRepository
{
    public Project CreateProject(Project project)
    {
        dbContext.Project.Add(project);
        dbContext.SaveChanges();

        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .First(p => p.Id == project.Id);
    }

    public Project? GetProject(int id)
    {
        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .FirstOrDefault(p => p.Id == id);
    }

    public List<Project> GetProjectsByUserId(string userId)
    {
        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .Where(p => p.UserId == userId)
            .ToList();
    }

    public List<Project> GetProjectsByRouteId(int routeId, string userId)
    {
        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .Where(p => p.RouteId == routeId && p.UserId == userId)
            .ToList();
    }

    public List<Project> GetProjectsByLocationId(int locationId, string userId)
    {
        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .Where(p => p.Route.ClimbLocationId == locationId && p.UserId == userId)
            .ToList();
    }

    public List<Project> GetRecentProjects(string userId, int count)
    {
        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.DateFinished ?? p.DateStarted)
            .Take(count)
            .ToList();
    }

    public Project UpdateProject(Project project)
    {
        dbContext.Project.Update(project);
        dbContext.SaveChanges();

        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .First(p => p.Id == project.Id);
    }

    public void DeleteProject(int id)
    {
        var project = dbContext.Project.Find(id);
        if (project != null)
        {
            dbContext.Project.Remove(project);
            dbContext.SaveChanges();
        }
    }

    public int GetAllProjectsCountWithoutFinishedDate(string userId)
    {
        return dbContext.Project
            .Where(p => p.UserId == userId && p.DateFinished == null)
            .Count();
    }

    public int GetCompletedProjectsCount(string userId)
    {
        return dbContext.Project
            .Where(p => p.UserId == userId && p.DateFinished != null)
            .Count();
    }

    public List<string> GetCompletedProjectGrades(string userId)
    {
        return dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Where(p => p.UserId == userId && p.DateFinished != null)
            .Select(p => p.Route.Grade.Name)
            .ToList();
    }

    public Dictionary<string, List<bool>> GetAllProjectGradesWithCompletionStatus(string userId)
    {
        var projects = dbContext.Project
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Where(p => p.UserId == userId)
            .Select(p => new { GradeName = p.Route.Grade.Name, IsCompleted = p.DateFinished != null })
            .ToList();

        return projects
            .GroupBy(p => p.GradeName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(p => p.IsCompleted).ToList()
            );
    }
}
