using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IAttemptService
{
    AttemptResponseContract CreateAttempt(AttemptRequestContract attemptRequest);
    AttemptResponseContract? GetAttempt(int id);
    List<AttemptResponseContract> GetAllAttempts();
    List<AttemptResponseContract> GetAttemptsByProjectId(int projectId);
    List<AttemptResponseContract> GetAttemptsBySessionId(int sessionId);
    AttemptResponseContract UpdateAttempt(int id, AttemptRequestContract attemptRequest);
    void DeleteAttempt(int id);
}
