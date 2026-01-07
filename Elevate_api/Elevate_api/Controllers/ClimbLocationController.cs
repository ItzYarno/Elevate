using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Route("climblocation")]
    [ApiController]
    public class ClimbLocationController(IClimbLocationService climbLocationService) : ControllerBase
    {
        [HttpGet("{climbLocationId}")]
        public ActionResult<ClimbLocationResponseContract> GetClimbLocation([FromRoute] int climbLocationId)
        {
            var climbLocation = climbLocationService.GetClimbLocation(climbLocationId);
            if (climbLocation is null) return NotFound();
            return Ok(climbLocation);
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult<ClimbLocationResponseContract> GetAllClimbLocations()
        {
            var climbLocations = climbLocationService.GetAllClimbLocations();
            if (climbLocations is null) return NotFound();
            return Ok(climbLocations);
        }

        [HttpPost]
        public ActionResult<ClimbLocationResponseContract> CreateClimbLocation([FromBody] ClimbLocationRequestContract climbLocationRequest)
        {
            var climbLocation = climbLocationService.CreateClimbLocation(climbLocationRequest);
            return CreatedAtAction(nameof(GetClimbLocation), new { climbLocationId = climbLocation.Id }, climbLocation);
        }

        [HttpPut("{climbLocationId}")]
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

        [HttpDelete("{climbLocationId}")]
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
