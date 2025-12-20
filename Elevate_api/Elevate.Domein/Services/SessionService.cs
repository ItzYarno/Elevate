using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Services;

public class SessionService(ISessionRepository sessionRepository) : ISessionService
{
    public SessionResponseContract CreateSession(SessionRequestContract sessionRequest)
    {
        if (sessionRequest.StartSession == null)
        {
            sessionRequest.StartSession = DateTime.Now;
        }
        var sessionEntity = sessionRequest.AsEntity();
        var createdSession = sessionRepository.CreateSession(sessionEntity);
        return createdSession.AsModel().AsResponseC();
    }

    public List<SessionResponseContract> GetAllSessions()
    {
        return sessionRepository.GetAllSessions()
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public SessionResponseContract? GetSession(int id)
    {
        var session = sessionRepository.GetSession(id);
        return session?.AsModel().AsResponseC();
    }

    public List<SessionResponseContract> GetSessionsByUserId(int userId)
    {
        return sessionRepository.GetSessionsByUserId(userId)
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public List<SessionResponseContract> GetSessionsByClimbLocationId(int climbLocationId)
    {
        return sessionRepository.GetSessionsByClimbLocationId(climbLocationId)
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public SessionResponseContract UpdateSession(int id, SessionRequestContract sessionRequest)
    {
        var existingSession = sessionRepository.GetSession(id);
        if (existingSession == null)
        {
            throw new KeyNotFoundException($"Session with id {id} not found");
        }

        existingSession.UserId = sessionRequest.UserId;
        existingSession.ClimbLocationId = sessionRequest.ClimbLocationId;
        if (sessionRequest.StartSession != null)
        {
            existingSession.StartSession = sessionRequest.StartSession;
        }
        existingSession.EndSession = sessionRequest.EndSession;

        var updatedSession = sessionRepository.UpdateSession(existingSession);
        return updatedSession.AsModel().AsResponseC();
    }

    public void DeleteSession(int id)
    {
        sessionRepository.DeleteSession(id);
    }
}
