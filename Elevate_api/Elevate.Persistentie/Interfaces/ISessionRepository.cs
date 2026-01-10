using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface ISessionRepository
{
    Session? GetSession(int id, string userId);
    List<Session> GetAllSessions(string userId);
    List<Session> GetSessionsByUserId(string userId);
    List<Session> GetSessionsByClimbLocationId(int climbLocationId, string userId);
    List<Session> GetSessionsByMonths(int months, string userId);
    Session? GetLatestSession(string userId);
    Session CreateSession(Session session);
    Session UpdateSession(Session session, string userId);
    void DeleteSession(int id, string userId);
}
