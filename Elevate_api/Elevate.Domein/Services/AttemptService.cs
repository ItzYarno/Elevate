using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Services;

public class AttemptService(IAttemptRepository attemptRepository, IProjectService projectService, ISessionService sessionService) : IAttemptService
{
    public AttemptResponseContract CreateAttempt(AttemptRequestContract attemptRequest, string UserId)
    {
        // Business rule: Validate project ownership
        var project = projectService.GetProject(attemptRequest.ProjectId, UserId);
        if (project == null || project.UserId != UserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to create an attempt for this project.");
        }

        // Business rule: Validate session ownership
        var session = sessionService.GetSession(attemptRequest.SessionId, UserId);
        if (session == null || session.UserId != UserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to create an attempt for this session.");
        }

        // Orchestration: Map, create, and return
        var attemptEntity = attemptRequest.AsEntity();
        var createdAttempt = attemptRepository.CreateAttempt(attemptEntity);
        return createdAttempt.AsModel().AsResponseC();
    }

    public List<AttemptResponseContract> GetAllAttempts(string UserId)
    {
        // Data retrieval: Delegate filtering to repository
        var attempts = attemptRepository.GetAllAttemptsByUserId(UserId);
        
        // Mapping: Transform to response contracts
        return attempts.Select(a => a.AsModel().AsResponseC()).ToList();
    }

    public AttemptResponseContract? GetAttempt(int id, string UserId)
    {
        var attempt = attemptRepository.GetAttempt(id);
        if (attempt == null) return null;

        if (attempt.Project.UserId != UserId && attempt.Session.UserId != UserId)
        {
            return null;
        }

        return attempt.AsModel().AsResponseC();
    }

    public List<AttemptResponseContract> GetAttemptsByProjectId(int projectId, string UserId)
    {
        // Data retrieval: Delegate filtering to repository
        var attempts = attemptRepository.GetAttemptsByProjectIdAndUserId(projectId, UserId);
        
        // Mapping: Transform to response contracts
        return attempts.Select(a => a.AsModel().AsResponseC()).ToList();
    }

    public List<AttemptResponseContract> GetAttemptsBySessionId(int sessionId, string UserId)
    {
        var attempts = attemptRepository.GetAttemptsBySessionIdAndUserId(sessionId, UserId);
        return attempts.Select(a => a.AsModel().AsResponseC()).ToList();
    }

    public AttemptResponseContract UpdateAttempt(int id, AttemptRequestContract attemptRequest, string UserId)
    {
        var existingAttempt = attemptRepository.GetAttempt(id);
        if (existingAttempt == null)
        {
            throw new Exception($"Attempt with id {id} not found");
        }

        if (existingAttempt.Project.UserId != UserId && existingAttempt.Session.UserId != UserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to update this attempt.");
        }

        existingAttempt.ProjectId = attemptRequest.ProjectId;
        existingAttempt.SessionId = attemptRequest.SessionId;
        existingAttempt.Results = Enum.Parse<Domain.Model.Results>(attemptRequest.Results);

        var updatedAttempt = attemptRepository.UpdateAttempt(existingAttempt);
        return updatedAttempt.AsModel().AsResponseC();
    }

    public void DeleteAttempt(int id, string UserId)
    {
        var attempt = attemptRepository.GetAttempt(id);
        if (attempt == null) return;

        if (attempt.Project.UserId != UserId && attempt.Session.UserId != UserId)
        {
            throw new UnauthorizedAccessException("You do not have permission to delete this attempt.");
        }

        attemptRepository.DeleteAttempt(id);
    }
}
