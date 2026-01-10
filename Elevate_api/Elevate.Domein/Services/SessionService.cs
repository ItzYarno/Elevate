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
    public SessionResponseContract CreateSession(SessionRequestContract sessionRequest, string userId)
    {
        if (sessionRequest.StartSession == null)
        {
            sessionRequest.StartSession = DateTime.UtcNow;
        }
        var sessionEntity = sessionRequest.AsEntity();
        sessionEntity.UserId = userId;
        var createdSession = sessionRepository.CreateSession(sessionEntity);
        return createdSession.AsModel().AsResponseC();
    }

    public List<SessionResponseContract> GetAllSessions(string userId)
    {
        return sessionRepository.GetAllSessions(userId)
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public SessionResponseContract? GetSession(int id, string userId)
    {
        var session = sessionRepository.GetSession(id, userId);
        return session?.AsModel().AsResponseC();
    }

    public List<SessionResponseContract> GetSessionsByUserId(string userId)
    {
        return sessionRepository.GetSessionsByUserId(userId)
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public List<SessionResponseContract> GetSessionsByClimbLocationId(int climbLocationId, string userId)
    {
        return sessionRepository.GetSessionsByClimbLocationId(climbLocationId, userId)
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public List<SessionResponseContract> GetSessionsByMonths(int months, string userId)
    {
        return sessionRepository.GetSessionsByMonths(months, userId)
            .Select(s => s.AsModel().AsResponseC())
            .ToList();
    }

    public SessionResponseContract? GetLatestSession(string userId)
    {
        var session = sessionRepository.GetLatestSession(userId);
        return session?.AsModel().AsResponseC();
    }

    public SessionResponseContract UpdateSession(int id, SessionRequestContract sessionRequest, string userId)
    {
        var existingSession = sessionRepository.GetSession(id, userId);
        if (existingSession == null)
        {
            throw new KeyNotFoundException($"Session with id {id} not found");
        }
        if (existingSession.UserId != userId)
        {
            throw new UnauthorizedAccessException();
        }
        existingSession.ClimbLocationId = sessionRequest.ClimbLocationId;
        if (sessionRequest.StartSession != null)
        {
            existingSession.StartSession = sessionRequest.StartSession;
        }
        existingSession.EndSession = sessionRequest.EndSession;

        var updatedSession = sessionRepository.UpdateSession(existingSession, userId);
        return updatedSession.AsModel().AsResponseC();
    }

    public void DeleteSession(int id, string userId)
    {
        sessionRepository.DeleteSession(id, userId);
    }
}
