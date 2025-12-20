using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface ISessionService
{
    SessionResponseContract CreateSession(SessionRequestContract sessionRequest);
    SessionResponseContract? GetSession(int id);
    List<SessionResponseContract> GetAllSessions();
    List<SessionResponseContract> GetSessionsByUserId(int userId);
    List<SessionResponseContract> GetSessionsByClimbLocationId(int climbLocationId);
    SessionResponseContract UpdateSession(int id, SessionRequestContract sessionRequest);
    void DeleteSession(int id);
}
