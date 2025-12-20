using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IProjectService
{
    ProjectResponseContract CreateProject(ProjectRequestContract projectRequest);
    ProjectResponseContract? GetProject(int id);
    List<ProjectResponseContract> GetAllProjects();
    List<ProjectResponseContract> GetProjectsByUserId(int userId);
    List<ProjectResponseContract> GetProjectsByRouteId(int routeId);
    ProjectResponseContract UpdateProject(int id, ProjectRequestContract projectRequest);
    void DeleteProject(int id);
}
