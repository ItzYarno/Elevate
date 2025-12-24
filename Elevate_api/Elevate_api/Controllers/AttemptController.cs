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
        [HttpGet("{attemptId}")]
        public ActionResult<AttemptResponseContract> GetAttempt([FromRoute] int attemptId)
        {
            var attempt = attemptService.GetAttempt(attemptId);
            if (attempt is null) return NotFound();
            return Ok(attempt);
        }

        [HttpGet]
        public ActionResult<List<AttemptResponseContract>> GetAllAttempts()
        {
            var attempts = attemptService.GetAllAttempts();
            return Ok(attempts);
        }

        [HttpGet("project/{projectId}")]
        public ActionResult<List<AttemptResponseContract>> GetAttemptsByProjectId([FromRoute] int projectId)
        {
            var attempts = attemptService.GetAttemptsByProjectId(projectId);
            return Ok(attempts);
        }

        [HttpGet("session/{sessionId}")]
        public ActionResult<List<AttemptResponseContract>> GetAttemptsBySessionId([FromRoute] int sessionId)
        {
            var attempts = attemptService.GetAttemptsBySessionId(sessionId);
            return Ok(attempts);
        }

        [HttpPost]
        public ActionResult<AttemptResponseContract> CreateAttempt([FromBody] AttemptRequestContract attemptRequest)
        {
            var attempt = attemptService.CreateAttempt(attemptRequest);
            return CreatedAtAction(nameof(GetAttempt), new { attemptId = attempt.Id }, attempt);
        }

        [HttpPut("{attemptId}")]
        public ActionResult<AttemptResponseContract> UpdateAttempt([FromRoute] int attemptId, [FromBody] AttemptRequestContract attemptRequest)
        {
            try
            {
                var attempt = attemptService.UpdateAttempt(attemptId, attemptRequest);
                return Ok(attempt);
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
                attemptService.DeleteAttempt(attemptId);
                return NoContent();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }
}
