using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize(Policy = "UserReadPolicy")]
    [Authorize(Roles = "Admin")]
    [Route("session")]
    [ApiController]
    public class SessionController(ISessionService sessionService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst("sub")?.Value;
        
        /// <summary>
        /// Haalt een specifieke sessie op basis van ID
        /// </summary>
        [HttpGet("{sessionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<SessionResponseContract> GetSession([FromRoute] int sessionId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var session = sessionService.GetSession(sessionId, userId);
            if (session is null) return NotFound();
            return Ok(session);
        }

        /// <summary>
        /// Haalt alle sessies van de gebruiker op
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<SessionResponseContract>> GetAllSessions()
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var sessions = sessionService.GetAllSessions(userId);
            return Ok(sessions);
        }

        /// <summary>
        /// Haalt de laatste sessie van de ingelogde gebruiker op
        /// </summary>
        [HttpGet("latest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<SessionResponseContract> GetLatestSession()
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var session = sessionService.GetLatestSession(userId);
            if (session == null) return NotFound();
            return Ok(session);
        }

        /// <summary>
        /// Haalt sessies op van de laatste X maanden
        /// </summary>
        [HttpGet("months/{months}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<SessionResponseContract>> GetSessionsByMonths([FromRoute] int months)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var sessions = sessionService.GetSessionsByMonths(months, userId);
            return Ok(sessions);
        }

        /// <summary>
        /// Haalt alle sessies voor een specifieke klimlocatie op
        /// </summary>
        [HttpGet("location/{climbLocationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<SessionResponseContract>> GetSessionsByClimbLocationId([FromRoute] int climbLocationId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var sessions = sessionService.GetSessionsByClimbLocationId(climbLocationId, userId);
            return Ok(sessions);
        }

        /// <summary>
        /// Creëert een nieuwe sessie
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<SessionResponseContract> CreateSession([FromBody] SessionRequestContract sessionRequest)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var session = sessionService.CreateSession(sessionRequest, userId);
            return CreatedAtAction(nameof(GetSession), new { sessionId = session.Id }, session);
        }

        /// <summary>
        /// Werkt een bestaande sessie bij
        /// </summary>
        [HttpPut("{sessionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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

        /// <summary>
        /// Verwijdert een sessie
        /// </summary>
        [HttpDelete("{sessionId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
