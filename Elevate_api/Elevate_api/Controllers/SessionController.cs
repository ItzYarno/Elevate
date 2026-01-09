using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Route("session")]
    [ApiController]
    public class SessionController(ISessionService sessionService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        [HttpGet("{sessionId}")]
        public ActionResult<SessionResponseContract> GetSession([FromRoute] int sessionId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var session = sessionService.GetSession(sessionId, userId);
            if (session is null) return NotFound();
            return Ok(session);
        }

        [HttpGet]
        public ActionResult<List<SessionResponseContract>> GetAllSessions()
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var sessions = sessionService.GetAllSessions(userId);
            return Ok(sessions);
        }

        [HttpGet("months/{months}")]
        public ActionResult<List<SessionResponseContract>> GetSessionsByMonths([FromRoute] int months)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var sessions = sessionService.GetSessionsByMonths(months, userId);
            return Ok(sessions);
        }

        [HttpGet("location/{climbLocationId}")]
        public ActionResult<List<SessionResponseContract>> GetSessionsByClimbLocationId([FromRoute] int climbLocationId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var sessions = sessionService.GetSessionsByClimbLocationId(climbLocationId, userId);
            return Ok(sessions);
        }

        [HttpPost]
        public ActionResult<SessionResponseContract> CreateSession([FromBody] SessionRequestContract sessionRequest)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var session = sessionService.CreateSession(sessionRequest, userId);
            return CreatedAtAction(nameof(GetSession), new { sessionId = session.Id }, session);
        }

        [HttpPut("{sessionId}")]
        public ActionResult<SessionResponseContract> UpdateSession([FromRoute] int sessionId, [FromBody] SessionRequestContract sessionRequest)
        {
            try
            {
                var userId = GetUserId();
                if (userId == null) return Forbid();
                var session = sessionService.UpdateSession(sessionId, sessionRequest, userId);
                return Ok(session);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{sessionId}")]
        public ActionResult DeleteSession([FromRoute] int sessionId)
        {
            try
            {
                var userId = GetUserId();
                if (userId == null) return Forbid();
                sessionService.DeleteSession(sessionId, userId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
