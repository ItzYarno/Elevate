using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Route("route")]
    [ApiController]
    public class RouteController(IRouteService routeService) : ControllerBase
    {
        [HttpGet("{routeId}")]
        public ActionResult<RouteResponseContract> GetRoute([FromRoute] int routeId)
        {
            var route = routeService.GetRoute(routeId);
            if (route is null) return NotFound();
            return Ok(route);
        }

        [HttpGet]
        public ActionResult<RouteResponseContract> GetAllRoutes()
        {
            var routes = routeService.GetAllRoutes();
            if (routes is null) return NotFound();
            return Ok(routes);
        }

        [AllowAnonymous]
        [HttpGet("location/{locationId}")]
        public ActionResult<List<RouteResponseContract>> GetAllRoutesByLocationId([FromRoute] int locationId)
        {
            var routes = routeService.GetAllRoutesByLocationId(locationId);
            return Ok(routes);
        }

        [HttpPost]
        public ActionResult<RouteResponseContract> CreateRoute([FromBody] RouteRequestContract routeRequest)
        {
            var route = routeService.CreateRoute(routeRequest);
            return CreatedAtAction(nameof(GetRoute), new { routeId = route.Id }, route);
        }
    }
}
