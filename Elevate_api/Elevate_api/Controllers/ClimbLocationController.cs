using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Elevate.Domain.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Route("climblocation")]
    [ApiController]
    public class ClimbLocationController(IClimbLocationService climbLocationService) : ControllerBase
    {
        [HttpGet("{climblocationId}")]
        public ActionResult<ClimbLocationResponseContract> GetClimblocation([FromRoute] int climblocationId)
        {
            var climblocation = climbLocationService.GetClimbLocation(climblocationId);
            if (climblocation is null) return NotFound();
            return Ok(climblocation);
        }

        [HttpGet]
        public ActionResult<ClimbLocationResponseContract> GetAllClimblocations()
        {
            var Climblocations = climbLocationService.GetAllClimbLocations();
            if (Climblocations is null) return NotFound();
            return Ok(Climblocations);
        }

        [HttpPost]
        public ActionResult<ClimbLocationResponseContract> CreateClimblocation([FromBody] ClimbLocationRequestContract climbLocationRequest)
        {
            var Climblocation = climbLocationService.CreateClimbLocation(climbLocationRequest);
            return CreatedAtAction(nameof(GetClimblocation), new { ClimblocationId = Climblocation.Id }, Climblocation);
        }

        [HttpPut("{climblocationId}")]
        public ActionResult<ClimbLocationResponseContract> UpdateClimblocation([FromRoute] int climblocationId, [FromBody] ClimbLocationRequestContract climbLocationRequest)
        {
            try
            {
                var updatedClimblocation = climbLocationService.UpdateClimbLocation(climblocationId, climbLocationRequest);
                return Ok(updatedClimblocation);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{climblocationId}")]
        public ActionResult DeleteClimblocation([FromRoute] int climblocationId)
        {
            try
            {
                climbLocationService.DeleteClimbLocation(climblocationId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
