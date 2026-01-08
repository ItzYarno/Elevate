using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IProjectService
{
    ProjectResponseContract CreateProject(ProjectRequestContract projectRequest, string userId);
    ProjectResponseContract? GetProject(int id, string userId);
    List<ProjectResponseContract> GetProjectsByUserId(string userId);
    List<ProjectResponseContract> GetProjectsByRouteId(int routeId, string userId);
    List<ProjectResponseContract> GetProjectsByLocationId(int locationId, string userId);
    List<ProjectResponseContract> GetRecentProjects(string userId, int count = 3);
    ProjectResponseContract UpdateProject(int id, ProjectRequestContract projectRequest, string userId);
    void DeleteProject(int id, string userId);
}
