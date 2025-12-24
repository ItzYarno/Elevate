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
        [HttpGet("{sessionId}")]
        public ActionResult<SessionResponseContract> GetSession([FromRoute] int sessionId)
        {
            var session = sessionService.GetSession(sessionId);
            if (session is null) return NotFound();
            return Ok(session);
        }

        [HttpGet]
        public ActionResult<List<SessionResponseContract>> GetAllSessions()
        {
            var sessions = sessionService.GetAllSessions();
            return Ok(sessions);
        }

        [HttpGet("user/{userId}")]
        public ActionResult<List<SessionResponseContract>> GetSessionsByUserId([FromRoute] int userId)
        {
            var sessions = sessionService.GetSessionsByUserId(userId);
            return Ok(sessions);
        }

        [HttpGet("location/{climbLocationId}")]
        public ActionResult<List<SessionResponseContract>> GetSessionsByClimbLocationId([FromRoute] int climbLocationId)
        {
            var sessions = sessionService.GetSessionsByClimbLocationId(climbLocationId);
            return Ok(sessions);
        }

        [HttpPost]
        public ActionResult<SessionResponseContract> CreateSession([FromBody] SessionRequestContract sessionRequest)
        {
            var session = sessionService.CreateSession(sessionRequest);
            return CreatedAtAction(nameof(GetSession), new { sessionId = session.Id }, session);
        }

        [HttpPut("{sessionId}")]
        public ActionResult<SessionResponseContract> UpdateSession([FromRoute] int sessionId, [FromBody] SessionRequestContract sessionRequest)
        {
            try
            {
                var session = sessionService.UpdateSession(sessionId, sessionRequest);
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
                sessionService.DeleteSession(sessionId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
