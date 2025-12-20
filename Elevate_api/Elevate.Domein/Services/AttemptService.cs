using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Services;

public class AttemptService(IAttemptRepository attemptRepository) : IAttemptService
{
    public AttemptResponseContract CreateAttempt(AttemptRequestContract attemptRequest)
    {
        var attemptEntity = attemptRequest.AsEntity();
        var createdAttempt = attemptRepository.CreateAttempt(attemptEntity);
        return createdAttempt.AsModel().AsResponseC();
    }

    public List<AttemptResponseContract> GetAllAttempts()
    {
        return attemptRepository.GetAllAttempts()
            .Select(a => a.AsModel().AsResponseC())
            .ToList();
    }

    public AttemptResponseContract? GetAttempt(int id)
    {
        var attempt = attemptRepository.GetAttempt(id);
        return attempt?.AsModel().AsResponseC();
    }

    public List<AttemptResponseContract> GetAttemptsByProjectId(int projectId)
    {
        return attemptRepository.GetAttemptsByProjectId(projectId)
            .Select(a => a.AsModel().AsResponseC())
            .ToList();
    }

    public List<AttemptResponseContract> GetAttemptsBySessionId(int sessionId)
    {
        return attemptRepository.GetAttemptsBySessionId(sessionId)
            .Select(a => a.AsModel().AsResponseC())
            .ToList();
    }

    public AttemptResponseContract UpdateAttempt(int id, AttemptRequestContract attemptRequest)
    {
        var existingAttempt = attemptRepository.GetAttempt(id);
        if (existingAttempt == null)
        {
            throw new Exception($"Attempt with id {id} not found");
        }

        existingAttempt.ProjectId = attemptRequest.ProjectId;
        existingAttempt.SessionId = attemptRequest.SessionId;
        existingAttempt.Results = Enum.Parse<Domain.Model.Results>(attemptRequest.Results);

        var updatedAttempt = attemptRepository.UpdateAttempt(existingAttempt);
        return updatedAttempt.AsModel().AsResponseC();
    }

    public void DeleteAttempt(int id)
    {
        attemptRepository.DeleteAttempt(id);
    }
}
