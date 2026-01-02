using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers;

[Route("userlocations")]
[ApiController]
public class UserLocationController(IUserLocationService userLocationService) : ControllerBase
{
	[HttpGet]
	public ActionResult<List<UserLocationResponseContract>> GetUserLocations()
	{
		// AUTH verwijderd: geen userId check
		return userLocationService.GetUserLocations(null);
	}

	[HttpGet("{id}")]
	public ActionResult<UserLocationResponseContract> GetUserLocation(int id)
	{
		// AUTH verwijderd: geen userId check
		var result = userLocationService.GetUserLocation(id, null);
		if (result == null) return NotFound();
		return result;
	}

	[HttpPost]
	public ActionResult<UserLocationResponseContract> CreateUserLocation([FromBody] UserLocationRequestContract request)
	{
		// AUTH verwijderd: geen userId check
		request.UserId = null;
		var created = userLocationService.CreateUserLocation(request);
		return CreatedAtAction(nameof(GetUserLocation), new { id = created.Id }, created);
	}

	[HttpPut("{id}")]
	public ActionResult<UserLocationResponseContract> UpdateUserLocation(int id, [FromBody] UserLocationRequestContract request)
	{
		// AUTH verwijderd: geen userId check
		var updated = userLocationService.UpdateUserLocation(id, request, null);
		return Ok(updated);
	}

	[HttpDelete("{id}")]
	public IActionResult DeleteUserLocation(int id)
	{
		// AUTH verwijderd: geen userId check
		userLocationService.DeleteUserLocation(id, null);
		return NoContent();
	}
}
