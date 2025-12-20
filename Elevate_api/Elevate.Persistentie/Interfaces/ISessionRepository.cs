using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface ISessionRepository
{
    Session? GetSession(int id);
    List<Session> GetAllSessions();
    List<Session> GetSessionsByUserId(int userId);
    List<Session> GetSessionsByClimbLocationId(int climbLocationId);
    Session CreateSession(Session session);
    Session UpdateSession(Session session);
    void DeleteSession(int id);
}
