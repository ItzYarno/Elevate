using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Services;

public class ProjectService(IProjectRepository projectRepository) : IProjectService
{
    public ProjectResponseContract CreateProject(ProjectRequestContract projectRequest, string userId)
    {
        if (projectRequest.DateStarted == null)
        {
            projectRequest.DateStarted = DateTime.Now;
        }
        projectRequest.UserId = userId;
        var projectEntity = projectRequest.AsEntity();
        var createdProject = projectRepository.CreateProject(projectEntity);
        return createdProject.AsModel().AsResponseC();
    }

    public List<ProjectResponseContract> GetAllProjects(string userId)
    {
        return projectRepository.GetAllProjects()
            .Where(p => p.UserId == userId)
            .Select(p => p.AsModel().AsResponseC())
            .ToList();
    }

    public ProjectResponseContract? GetProject(int id, string userId)
    {
        var project = projectRepository.GetProject(id);
        if (project == null || project.UserId != userId)
            return null;
        return project.AsModel().AsResponseC();
    }

    public List<ProjectResponseContract> GetProjectsByUserId(int userId)
    {
        return projectRepository.GetProjectsByUserId(userId)
            .Select(p => p.AsModel().AsResponseC())
            .ToList();
    }

    public List<ProjectResponseContract> GetProjectsByRouteId(int routeId, string userId)
    {
        return projectRepository.GetProjectsByRouteId(routeId)
            .Where(p => p.UserId == userId)
            .Select(p => p.AsModel().AsResponseC())
            .ToList();
    }

    public ProjectResponseContract UpdateProject(int id, ProjectRequestContract projectRequest, string userId)
    {
        var existingProject = projectRepository.GetProject(id);
        if (existingProject == null || existingProject.UserId != userId)
        {
            throw new KeyNotFoundException($"Project with id {id} not found or not authorized");
        }

        existingProject.RouteId = projectRequest.RouteId;
        if (projectRequest.DateStarted != null)
        {
            existingProject.DateStarted = projectRequest.DateStarted.Value;
        }
        existingProject.DateFinished = projectRequest.DateFinished;

        var updatedProject = projectRepository.UpdateProject(existingProject);
        return updatedProject.AsModel().AsResponseC();
    }

    public void DeleteProject(int id, string userId)
    {
        var project = projectRepository.GetProject(id);
        if (project == null || project.UserId != userId)
        {
            throw new KeyNotFoundException($"Project with id {id} not found or not authorized");
        }
        projectRepository.DeleteProject(id);
    }
}
