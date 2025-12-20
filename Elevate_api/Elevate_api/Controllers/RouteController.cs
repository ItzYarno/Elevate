using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Route("route")]
    [ApiController]
    public class RouteController(IRouteService RouteService) : ControllerBase
    {
        [HttpGet("{RouteId}")]
        public ActionResult<RouteResponseContract> GetRoute([FromRoute] int RouteId)
        {
            var Route = RouteService.GetRoute(RouteId);
            if (Route is null) return NotFound();
            return Ok(Route);
        }

        [HttpGet]
        public ActionResult<RouteResponseContract> GetAllRoutes()
        {
            var Routes = RouteService.GetAllRoutes();
            if (Routes is null) return NotFound();
            return Ok(Routes);
        }

        [HttpPost]
        public ActionResult<RouteResponseContract> CreateRoute([FromBody] RouteRequestContract RouteRequest)
        {
            var Route = RouteService.CreateRoute(RouteRequest);
            return CreatedAtAction(nameof(GetRoute), new { RouteId = Route.Id }, Route);
        }
    }
}
