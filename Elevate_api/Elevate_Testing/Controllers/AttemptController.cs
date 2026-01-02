using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
	[Route("attempt")]
	[ApiController]
	public class AttemptController(IAttemptService attemptService) : ControllerBase
	{
		[HttpGet("{attemptId}")]
		public ActionResult<AttemptResponseContract> GetAttempt([FromRoute] int attemptId)
		{
			try
			{
				// AUTH verwijderd: geen UserId check
				var attempt = attemptService.GetAttempt(attemptId, null);
				if (attempt is null) return NotFound();
				return Ok(attempt);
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
				// AUTH verwijderd: geen UserId check
				var attempts = attemptService.GetAllAttempts(null);
				return Ok(attempts);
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
				// AUTH verwijderd: geen UserId check
				var attempts = attemptService.GetAttemptsByProjectId(projectId, null);
				return Ok(attempts);
			}
			catch (Exception)
			{
				return NotFound();
			}
		}
		// ...rest van de controller code zonder AUTH checks...
	}
}
