using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize(Policy = "UserReadPolicy")]
    [Authorize(Roles = "Admin")]
    [Route("route")]
    [ApiController]
    public class RouteController(IRouteService routeService) : ControllerBase
    {
        /// <summary>
        /// Haalt een specifieke route op basis van ID
        /// </summary>
        [HttpGet("{routeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RouteResponseContract> GetRoute([FromRoute] int routeId)
        {
            var route = routeService.GetRoute(routeId);
            if (route is null) return NotFound();
            return Ok(route);
        }

        /// <summary>
        /// Haalt alle routes op
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RouteResponseContract> GetAllRoutes()
        {
            var routes = routeService.GetAllRoutes();
            if (routes is null) return NotFound();
            return Ok(routes);
        }

        /// <summary>
        /// Haalt alle routes voor een specifieke locatie op
        /// </summary>
        [AllowAnonymous]
        [HttpGet("location/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<RouteResponseContract>> GetAllRoutesByLocationId([FromRoute] int locationId)
        {
            var routes = routeService.GetAllRoutesByLocationId(locationId);
            return Ok(routes);
        }

        /// <summary>
        /// Creëert een nieuwe route
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "AdminWritePolicy")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<RouteResponseContract> CreateRoute([FromBody] RouteRequestContract routeRequest)
        {
            var route = routeService.CreateRoute(routeRequest);
            return CreatedAtAction(nameof(GetRoute), new { routeId = route.Id }, route);
        }
    }
}
