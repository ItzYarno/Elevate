using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Repositorys;

public class SessionRepository(ElevateContext dbContext) : ISessionRepository
{
    public Session CreateSession(Session session)
    {
        dbContext.Session.Add(session);
        dbContext.SaveChanges();
        return dbContext.Session
            .Include(s => s.ClimbLocation)
            .First(s => s.Id == session.Id && s.UserId == session.UserId);
    }

    public List<Session> GetAllSessions(string userId)
    {
        return dbContext.Session
            .Include(s => s.ClimbLocation)
            .Where(s => s.UserId == userId)
            .ToList();
    }

    public Session? GetSession(int id, string userId)
    {
        return dbContext.Session
            .Include(s => s.ClimbLocation)
            .FirstOrDefault(s => s.Id == id && s.UserId == userId);
    }

    public List<Session> GetSessionsByUserId(string userId)
    {
        return dbContext.Session
            .Include(s => s.ClimbLocation)
            .Where(s => s.UserId == userId)
            .ToList();
    }

    public List<Session> GetSessionsByClimbLocationId(int climbLocationId, string userId)
    {
        return dbContext.Session
            .Include(s => s.ClimbLocation)
            .Where(s => s.ClimbLocationId == climbLocationId && s.UserId == userId)
            .ToList();
    }

    public Session UpdateSession(Session session, string userId)
    {
        var existing = dbContext.Session.FirstOrDefault(s => s.Id == session.Id && s.UserId == userId);
        if (existing == null) throw new KeyNotFoundException();
        dbContext.Entry(existing).CurrentValues.SetValues(session);
        dbContext.SaveChanges();
        return dbContext.Session
            .Include(s => s.ClimbLocation)
            .First(s => s.Id == session.Id && s.UserId == userId);
    }

    public void DeleteSession(int id, string userId)
    {
        var session = dbContext.Session.FirstOrDefault(s => s.Id == id && s.UserId == userId);
        if (session != null)
        {
            dbContext.Session.Remove(session);
            dbContext.SaveChanges();
        }
    }
}
