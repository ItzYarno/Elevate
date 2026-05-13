using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Elevate.Api.Controllers;

[Authorize(Policy = "UserReadPolicy")]
[Authorize(Roles = "Admin")]
[Route("userlocations")]
[ApiController]
public class UserLocationController(IUserLocationService userLocationService) : ControllerBase
{
    /// <summary>
    /// Haalt alle gebruikerslocaties op
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<List<UserLocationResponseContract>> GetUserLocations()
    {
        var userId = User.FindFirst("sub")?.Value;
        foreach (var claim in User.Claims)
        {
            Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");
        }
        if (userId == null) return NotFound();
        return userLocationService.GetUserLocations(userId);
    }

    /// <summary>
    /// Haalt een specifieke gebruikerslocatie op basis van ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<UserLocationResponseContract> GetUserLocation(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        foreach (var claim in User.Claims)
        {
            Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");
        }
        if (userId == null) return Forbid();
        var result = userLocationService.GetUserLocation(id, userId);
        if (result == null) return NotFound();
        return result;
    }

    /// <summary>
    /// Creëert een nieuwe gebruikerslocatie
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<UserLocationResponseContract> CreateUserLocation([FromBody] UserLocationRequestContract request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Forbid();
        request.UserId = userId;
        var created = userLocationService.CreateUserLocation(request);
        return CreatedAtAction(nameof(GetUserLocation), new { id = created.Id }, created);
    }

    /// <summary>
    /// Werkt een bestaande gebruikerslocatie bij
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<UserLocationResponseContract> UpdateUserLocation(int id, [FromBody] UserLocationRequestContract request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Forbid();
        var updated = userLocationService.UpdateUserLocation(id, request, userId);
        return Ok(updated);
    }

    /// <summary>
    /// Verwijdert een gebruikerslocatie
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult DeleteUserLocation(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Forbid();
        userLocationService.DeleteUserLocation(id, userId);
        return NoContent();
    }
}
