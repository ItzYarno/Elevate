using Elevate.api.contracts.Request;
using Elevate.api.contracts.Response;
using Elevate.domain.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.api.Controllers
{
    [Route("event")]
    [ApiController]
    [Authorize]
    public class EventController(IEventService eventService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<EventResponseContract>> CreateEventAsync(
        [FromBody] EventRequestContract eventRequest)
        {
            var created = await eventService.CreateEventAsync(eventRequest);
            return CreatedAtAction(nameof(GetEventAsync), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventResponseContract>> GetEventAsync(
            [FromRoute] string id)
        {
            var result = await eventService.GetEventAsync(id);

            if (result is null)
                return NotFound();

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
