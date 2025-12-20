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
    public ProjectResponseContract CreateProject(ProjectRequestContract projectRequest)
    {
        if (projectRequest.DateStarted == null)
        {
            projectRequest.DateStarted = DateTime.Now;
        }   
        var projectEntity = projectRequest.AsEntity();
        var createdProject = projectRepository.CreateProject(projectEntity);
        return createdProject.AsModel().AsResponseC();
    }

    public List<ProjectResponseContract> GetAllProjects()
    {
        return projectRepository.GetAllProjects()
            .Select(p => p.AsModel().AsResponseC())
            .ToList();
    }

    public ProjectResponseContract? GetProject(int id)
    {
        var project = projectRepository.GetProject(id);
        return project?.AsModel().AsResponseC();
    }

    public List<ProjectResponseContract> GetProjectsByUserId(int userId)
    {
        return projectRepository.GetProjectsByUserId(userId)
            .Select(p => p.AsModel().AsResponseC())
            .ToList();
    }

    public List<ProjectResponseContract> GetProjectsByRouteId(int routeId)
    {
        return projectRepository.GetProjectsByRouteId(routeId)
            .Select(p => p.AsModel().AsResponseC())
            .ToList();
    }

    public ProjectResponseContract UpdateProject(int id, ProjectRequestContract projectRequest)
    {
        var existingProject = projectRepository.GetProject(id);
        if (existingProject == null)
        {
            throw new KeyNotFoundException($"Project with id {id} not found");
        }

        existingProject.UserId = projectRequest.UserId;
        existingProject.RouteId = projectRequest.RouteId;
        if (projectRequest.DateStarted != null)
        {
            existingProject.DateStarted = projectRequest.DateStarted.Value;
        }
        existingProject.DateFinished = projectRequest.DateFinished;

        var updatedProject = projectRepository.UpdateProject(existingProject);
        return updatedProject.AsModel().AsResponseC();
    }

    public void DeleteProject(int id)
    {
        projectRepository.DeleteProject(id);
    }
}
