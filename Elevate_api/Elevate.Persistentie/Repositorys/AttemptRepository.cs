using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Repositorys;

public class AttemptRepository(ElevateContext dbContext) : IAttemptRepository
{
    public Attempt CreateAttempt(Attempt attempt)
    {
        dbContext.Attempt.Add(attempt);
        dbContext.SaveChanges();
        
        // Reload the attempt with its related entities
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .First(a => a.Id == attempt.Id);
    }

    public List<Attempt> GetAllAttemptsByUserId(string userId)
    {
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .Where(a => a.Project.UserId == userId || a.Session.UserId == userId)
            .ToList();
    }

    public Attempt? GetAttempt(int id)
    {
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .FirstOrDefault(a => a.Id == id);
    }

    public List<Attempt> GetAttemptsByProjectId(int projectId)
    {
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .Where(a => a.ProjectId == projectId)
            .ToList();
    }

    public List<Attempt> GetAttemptsByProjectIdAndUserId(int projectId, string userId)
    {
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .Where(a => a.ProjectId == projectId && a.Project.UserId == userId)
            .ToList();
    }

    public List<Attempt> GetAttemptsBySessionId(int sessionId)
    {
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .Where(a => a.SessionId == sessionId)
            .ToList();
    }

    public List<Attempt> GetAttemptsBySessionIdAndUserId(int sessionId, string userId)
    {
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .Where(a => a.SessionId == sessionId && a.Session.UserId == userId)
            .ToList();
    }

    public Attempt UpdateAttempt(Attempt attempt)
    {
        dbContext.Attempt.Update(attempt);
        dbContext.SaveChanges();
        
        // Reload the attempt with its related entities
        return dbContext.Attempt
            .Include(a => a.Project)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.ClimbLocation)
            .Include(a => a.Project)
                .ThenInclude(p => p.Route)
                    .ThenInclude(r => r.Grade)
            .Include(a => a.Session)
            .Include(a => a.Session)
                .ThenInclude(s => s.ClimbLocation)
            .First(a => a.Id == attempt.Id);
    }

    public void DeleteAttempt(int id)
    {
        var attempt = dbContext.Attempt.Find(id);
        if (attempt != null)
        {
            dbContext.Attempt.Remove(attempt);
            dbContext.SaveChanges();
        }
    }
}
