using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Route("attempt")]
    [ApiController]
    public class AttemptController(IAttemptService attemptService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        [HttpGet("{attemptId}")]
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

        [HttpGet]
        public ActionResult<List<AttemptResponseContract>> GetAllAttempts()
        {
            try
            {
                var UserId = GetUserId();
                // if (UserId == null) return Forbid();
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

        [HttpGet("project/{projectId}")]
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

        [HttpGet("session/{sessionId}")]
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

        [HttpPost]
        public ActionResult<AttemptResponseContract> CreateAttempt([FromBody] AttemptRequestContract attemptRequest)
        {
            try
            {
                var UserId = GetUserId();
                if (UserId == null) return Forbid();
                var attempt = attemptService.CreateAttempt(attemptRequest, UserId);
                return CreatedAtAction(nameof(GetAttempt), new { attemptId = attempt.Id }, attempt);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPut("{attemptId}")]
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

        [HttpDelete("{attemptId}")]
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
