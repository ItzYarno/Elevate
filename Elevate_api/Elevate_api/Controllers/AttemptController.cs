using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin")]
    [Route("attempt")]
    [ApiController]
    public class AttemptController(IAttemptService attemptService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst("sub")?.Value;

        /// <summary>
        /// Haalt een specifieke poging op basis van ID
        /// </summary>
        [HttpGet("{attemptId}")]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AttemptResponseContract> GetAttempt([FromRoute] int attemptId)
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                var attempt = attemptService.GetAttempt(attemptId, UserId);
                if (attempt is null) return NotFound();
                return Ok(attempt);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Haalt alle pogingen van de gebruiker op
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<AttemptResponseContract>> GetAllAttempts()
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                var attempts = attemptService.GetAllAttempts(UserId);
                return Ok(attempts);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Haalt alle pogingen voor een specifiek project op
        /// </summary>
        [HttpGet("project/{projectId}")]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<AttemptResponseContract>> GetAttemptsByProjectId([FromRoute] int projectId)
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                var attempts = attemptService.GetAttemptsByProjectId(projectId, UserId);
                return Ok(attempts);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Haalt alle pogingen voor een specifieke sessie op
        /// </summary>
        [HttpGet("session/{sessionId}")]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<AttemptResponseContract>> GetAttemptsBySessionId([FromRoute] int sessionId)
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                var attempts = attemptService.GetAttemptsBySessionId(sessionId, UserId);
                return Ok(attempts);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Creëert een nieuwe poging
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<AttemptResponseContract> CreateAttempt([FromBody] AttemptRequestContract attemptRequest)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var attempt = attemptService.CreateAttempt(attemptRequest, userId);
            return CreatedAtAction(nameof(GetAttempt), new { attemptId = attempt.Id }, attempt);
        }

        /// <summary>
        /// Werkt een bestaande poging bij
        /// </summary>
        [HttpPut("{attemptId}")]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AttemptResponseContract> UpdateAttempt([FromRoute] int attemptId, [FromBody] AttemptRequestContract attemptRequest)
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                var attempt = attemptService.UpdateAttempt(attemptId, attemptRequest, UserId);
                return Ok(attempt);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Verwijdert een poging
        /// </summary>
        [HttpDelete("{attemptId}")]
        [Authorize(Policy = "UserReadPolicy")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteAttempt([FromRoute] int attemptId)
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                attemptService.DeleteAttempt(attemptId, UserId);
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }
}
