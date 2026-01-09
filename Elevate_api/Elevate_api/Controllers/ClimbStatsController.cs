using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Elevate.Api.Controllers
{
    [Route("ClimbStats")]
    [Authorize]
    [ApiController]
    public class ClimbStatsController(IClimbStatsService climbStatsService) : ControllerBase
    {
        /// <summary>
        /// Haalt de volledige klimstatistieken van de gebruiker op
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ClimbStatsResponsecontract> GetClimbStats()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null) return Forbid();

            var stats = climbStatsService.GetFullClimbStats(userId);
            if (stats is null) return NotFound();
            return Ok(stats);
        }
    }
}
