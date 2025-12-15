using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Route("location")]
    [ApiController]
    public class LocationController(ILocationService locationService) : ControllerBase
    {
        [HttpGet("{locationId}")]
        public ActionResult<LocationResponseContract> GetLocation([FromRoute] int locationId)
        {
            var user = locationService.GetUser(locationId);
            if (user is null) return NotFound();
            return Ok(user);
        }

        [HttpGet]
        public ActionResult<LocationResponseContract> GetAllLocations()
        {
            var users = locationService.GetAllUsers();
            if (users is null) return NotFound();
            return Ok(users);
        }

        [HttpPost]
        public ActionResult<LocationResponseContract> CreateUser([FromBody] LocationRequestContract locationRequest)
        {
            var user = locationService.CreateUser(locationRequest);
            return CreatedAtAction(nameof(GetLocation), new { locationId = user.Id }, user);
        }
    }
}
