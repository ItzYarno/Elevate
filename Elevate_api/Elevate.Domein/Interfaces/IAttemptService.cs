using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IAttemptService
{
    AttemptResponseContract CreateAttempt(AttemptRequestContract attemptRequest, string UserId);
    AttemptResponseContract? GetAttempt(int id, string UserId);
    List<AttemptResponseContract> GetAllAttempts(string UserId);
    List<AttemptResponseContract> GetAttemptsByProjectId(int projectId, string UserId);
    List<AttemptResponseContract> GetAttemptsBySessionId(int sessionId, string UserId);
    AttemptResponseContract UpdateAttempt(int id, AttemptRequestContract attemptRequest, string UserId);
    void DeleteAttempt(int id, string UserId);
}
