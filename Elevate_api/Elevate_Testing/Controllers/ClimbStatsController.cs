using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
	[Route("ClimbStats")]
	[ApiController]
	public class ClimbStatsController(IClimbStatsService climbStatsService) : ControllerBase
	{
		[HttpGet]
		public ActionResult<ClimbStatsResponsecontract> GetClimbStats()
		{
			// AUTH verwijderd: geen userId check
			var stats = climbStatsService.GetFullClimbStats(null);
			if (stats is null) return NotFound();
			return Ok(stats);
		}
	}
}
