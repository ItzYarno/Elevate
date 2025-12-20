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
        
        // Reload the session with its related entities
        return dbContext.Session
            .Include(s => s.User)
            .Include(s => s.ClimbLocation)
            .First(s => s.Id == session.Id);
    }

    public List<Session> GetAllSessions()
    {
        return dbContext.Session
            .Include(s => s.User)
            .Include(s => s.ClimbLocation)
            .ToList();
    }

    public Session? GetSession(int id)
    {
        return dbContext.Session
            .Include(s => s.User)
            .Include(s => s.ClimbLocation)
            .FirstOrDefault(s => s.Id == id);
    }

    public List<Session> GetSessionsByUserId(int userId)
    {
        return dbContext.Session
            .Include(s => s.User)
            .Include(s => s.ClimbLocation)
            .Where(s => s.UserId == userId)
            .ToList();
    }

    public List<Session> GetSessionsByClimbLocationId(int climbLocationId)
    {
        return dbContext.Session
            .Include(s => s.User)
            .Include(s => s.ClimbLocation)
            .Where(s => s.ClimbLocationId == climbLocationId)
            .ToList();
    }

    public Session UpdateSession(Session session)
    {
        dbContext.Session.Update(session);
        dbContext.SaveChanges();
        
        return dbContext.Session
            .Include(s => s.User)
            .Include(s => s.ClimbLocation)
            .First(s => s.Id == session.Id);
    }

    public void DeleteSession(int id)
    {
        var session = dbContext.Session.Find(id);
        if (session != null)
        {
            dbContext.Session.Remove(session);
            dbContext.SaveChanges();
        }
    }
}
