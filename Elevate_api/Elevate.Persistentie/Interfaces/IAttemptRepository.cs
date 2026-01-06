using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IAttemptRepository
{
    Attempt? GetAttempt(int id);
    List<Attempt> GetAllAttemptsByUserId(string userId);
    List<Attempt> GetAttemptsByProjectId(int projectId);
    List<Attempt> GetAttemptsByProjectIdAndUserId(int projectId, string userId);
    List<Attempt> GetAttemptsBySessionId(int sessionId);
    List<Attempt> GetAttemptsBySessionIdAndUserId(int sessionId, string userId);
    Attempt CreateAttempt(Attempt attempt);
    Attempt UpdateAttempt(Attempt attempt);
    void DeleteAttempt(int id);
}
