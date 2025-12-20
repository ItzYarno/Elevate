using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IAttemptRepository
{
    Attempt? GetAttempt(int id);
    List<Attempt> GetAllAttempts();
    List<Attempt> GetAttemptsByProjectId(int projectId);
    List<Attempt> GetAttemptsBySessionId(int sessionId);
    Attempt CreateAttempt(Attempt attempt);
    Attempt UpdateAttempt(Attempt attempt);
    void DeleteAttempt(int id);
}
