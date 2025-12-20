using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IProjectRepository
{
    Project? GetProject(int id);
    List<Project> GetAllProjects();
    List<Project> GetProjectsByUserId(int userId);
    List<Project> GetProjectsByRouteId(int routeId);
    Project CreateProject(Project project);
    Project UpdateProject(Project project);
    void DeleteProject(int id);
}
