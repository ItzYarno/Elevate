using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize(Policy = "UserReadPolicy")]
    [Authorize(Roles = "Admin")]
    [Route("project")]
    [ApiController]
    public class ProjectController(IProjectService projectService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst("sub")?.Value;

        /// <summary>
        /// Haalt een specifiek project op basis van ID
        /// </summary>
        [HttpGet("{projectId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProjectResponseContract> GetProject([FromRoute] int projectId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var project = projectService.GetProject(projectId, userId);
            if (project is null) return NotFound();
            return Ok(project);
        }

        /// <summary>
        /// Haalt alle projecten van de gebruiker op
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<ProjectResponseContract>> GetAllUserProjects()
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var projects = projectService.GetProjectsByUserId(userId);
            return Ok(projects);
        }

        /// <summary>
        /// Haalt recente projecten van de gebruiker op
        /// </summary>
        [HttpGet("user/recent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<ProjectResponseContract>> GetRecentProjects()
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var projects = projectService.GetRecentProjects(userId, 3);
            return Ok(projects);
        }

        /// <summary>
        /// Haalt alle projecten voor een specifieke route op
        /// </summary>
        [HttpGet("route/{routeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<ProjectResponseContract>> GetProjectsByRouteId([FromRoute] int routeId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var projects = projectService.GetProjectsByRouteId(routeId, userId);
            return Ok(projects);
        }

        /// <summary>
        /// Haalt alle projecten voor een specifieke locatie op
        /// </summary>
        [HttpGet("location/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<List<ProjectResponseContract>> GetProjectsByLocationId([FromRoute] int locationId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var projects = projectService.GetProjectsByLocationId(locationId, userId);
            return Ok(projects);
        }

        /// <summary>
        /// Creëert een nieuw project
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<ProjectResponseContract> CreateProject([FromBody] ProjectRequestContract projectRequest)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            var project = projectService.CreateProject(projectRequest, userId);
            return CreatedAtAction(nameof(GetProject), new { projectId = project.Id }, project);
        }

        /// <summary>
        /// Werkt een bestaand project bij
        /// </summary>
        [HttpPut("{projectId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProjectResponseContract> UpdateProject([FromRoute] int projectId, [FromBody] ProjectRequestContract projectRequest)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            try
            {
                var project = projectService.UpdateProject(projectId, projectRequest, userId);
                return Ok(project);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Verwijdert een project
        /// </summary>
        [HttpDelete("{projectId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteProject([FromRoute] int projectId)
        {
            var userId = GetUserId();
            if (userId == null) return Forbid();
            try
            {
                projectService.DeleteProject(projectId, userId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
