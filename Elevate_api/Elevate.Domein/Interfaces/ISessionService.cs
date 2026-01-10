using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface ISessionService
{
    SessionResponseContract CreateSession(SessionRequestContract sessionRequest, string userId);
    SessionResponseContract? GetSession(int id, string userId);
    List<SessionResponseContract> GetAllSessions(string userId);
    List<SessionResponseContract> GetSessionsByUserId(string userId);
    List<SessionResponseContract> GetSessionsByClimbLocationId(int climbLocationId, string userId);
    List<SessionResponseContract> GetSessionsByMonths(int months, string userId);
    SessionResponseContract? GetLatestSession(string userId);
    SessionResponseContract UpdateSession(int id, SessionRequestContract sessionRequest, string userId);
    void DeleteSession(int id, string userId);
}
