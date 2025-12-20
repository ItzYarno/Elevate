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
        
        // Reload the project with its related entities
        return dbContext.Project
            .Include(p => p.User)
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .First(p => p.Id == project.Id);
    }

    public List<Project> GetAllProjects()
    {
        return dbContext.Project
            .Include(p => p.User)
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .ToList();
    }

    public Project? GetProject(int id)
    {
        return dbContext.Project
            .Include(p => p.User)
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .FirstOrDefault(p => p.Id == id);
    }

    public List<Project> GetProjectsByUserId(int userId)
    {
        return dbContext.Project
            .Include(p => p.User)
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .Where(p => p.UserId == userId)
            .ToList();
    }

    public List<Project> GetProjectsByRouteId(int routeId)
    {
        return dbContext.Project
            .Include(p => p.User)
            .Include(p => p.Route)
                .ThenInclude(r => r.Grade)
            .Include(p => p.Route)
                .ThenInclude(r => r.ClimbLocation)
            .Where(p => p.RouteId == routeId)
            .ToList();
    }

    public Project UpdateProject(Project project)
    {
        dbContext.Project.Update(project);
        dbContext.SaveChanges();
        
        return dbContext.Project
            .Include(p => p.User)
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
}
