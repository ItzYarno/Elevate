using Elevate.api.contracts.Request;
using Elevate.api.contracts.Response;
using Elevate.domain.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Elevate.api.Controllers
{
    [Route("event")]
    [ApiController]
    [Authorize]
    public class EventController(IEventService eventService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<EventResponseContract>> CreateEventAsync(
        [FromBody] EventRequestContract eventRequest)
        {
            var currentUserId = GetUserId();
            if (currentUserId == null) return Forbid();

            var created = await eventService.CreateEventAsync(eventRequest);
            return CreatedAtAction(nameof(GetEventAsync), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventResponseContract>> GetEventAsync(
            [FromRoute] string id)
        {
            var currentUserId = GetUserId();
            if (currentUserId == null) return Forbid();

            var result = await eventService.GetEventAsync(id);

            if (result is null) return NotFound();

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventResponseContract>>> GetAllEventsAsync()
        {
            var result = await eventService.GetAllEventsAsync();
            return Ok(result);
        }
    }
}
