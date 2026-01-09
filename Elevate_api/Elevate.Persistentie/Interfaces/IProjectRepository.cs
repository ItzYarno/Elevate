using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IProjectRepository
{
    Project? GetProject(int id);
    List<Project> GetProjectsByUserId(string userId);
    List<Project> GetProjectsByRouteId(int routeId, string userId);
    List<Project> GetProjectsByLocationId(int locationId, string userId);
    List<Project> GetRecentProjects(string userId, int count);
    Project CreateProject(Project project);
    Project UpdateProject(Project project);
    void DeleteProject(int id);
    int GetAllProjectsCountWithoutFinishedDate(string userId);
    int GetCompletedProjectsCount(string userId);
    List<string> GetCompletedProjectGrades(string userId);
    Dictionary<string, List<bool>> GetAllProjectGradesWithCompletionStatus(string userId);
}
