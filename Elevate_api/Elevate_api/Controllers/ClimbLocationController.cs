using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize(Policy = "UserReadPolicy")]
    [Authorize(Roles = "Admin")]
    [Route("climblocation")]
    [ApiController]
    public class ClimbLocationController(IClimbLocationService climbLocationService) : ControllerBase
    {
        /// <summary>
        /// Haalt een specifieke klimlocatie op basis van ID
        /// </summary>
        [HttpGet("{climbLocationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ClimbLocationResponseContract> GetClimbLocation([FromRoute] int climbLocationId)
        {
            var climbLocation = climbLocationService.GetClimbLocation(climbLocationId);
            if (climbLocation is null) return NotFound();
            return Ok(climbLocation);
        }

        /// <summary>
        /// Haalt alle klimlocaties op
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ClimbLocationResponseContract> GetAllClimbLocations()
        {
            var climbLocations = climbLocationService.GetAllClimbLocations();
            if (climbLocations is null) return NotFound();
            return Ok(climbLocations);
        }

        /// <summary>
        /// Creëert een nieuwe klimlocatie
        /// </summary>
        [Authorize(Policy = "AdminWritePolicy")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<ClimbLocationResponseContract> CreateClimbLocation([FromBody] ClimbLocationRequestContract climbLocationRequest)
        {
            var climbLocation = climbLocationService.CreateClimbLocation(climbLocationRequest);
            return CreatedAtAction(nameof(GetClimbLocation), new { climbLocationId = climbLocation.Id }, climbLocation);
        }

        /// <summary>
        /// Werkt een bestaande klimlocatie bij
        /// </summary>
        [Authorize(Policy = "AdminWritePolicy")]
        [HttpPut("{climbLocationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ClimbLocationResponseContract> UpdateClimbLocation([FromRoute] int climbLocationId, [FromBody] ClimbLocationRequestContract climbLocationRequest)
        {
            try
            {
                var updatedClimbLocation = climbLocationService.UpdateClimbLocation(climbLocationId, climbLocationRequest);
                return Ok(updatedClimbLocation);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Verwijdert een klimlocatie
        /// </summary>
        [Authorize(Policy = "AdminWritePolicy")]
        [HttpDelete("{climbLocationId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteClimbLocation([FromRoute] int climbLocationId)
        {
            try
            {
                climbLocationService.DeleteClimbLocation(climbLocationId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
