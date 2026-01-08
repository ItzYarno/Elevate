using System.Security.Claims;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Route("project")]
    [ApiController]
    public class ProjectController(IProjectService projectService) : ControllerBase
    {
        [HttpGet("{projectId}")]
        public ActionResult<ProjectResponseContract> GetProject([FromRoute] int projectId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Forbid();
            var project = projectService.GetProject(projectId, userId);
            if (project is null) return NotFound();
            return Ok(project);
        }

        [HttpGet]
        public ActionResult<List<ProjectResponseContract>> GetAllUserProjects()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Forbid();
            var projects = projectService.GetProjectsByUserId(userId);
            return Ok(projects);
        }

        [HttpGet("user/recent")]
        public ActionResult<List<ProjectResponseContract>> GetRecentProjects()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Forbid();
            var projects = projectService.GetRecentProjects(userId, 3);
            return Ok(projects);
        }


        [HttpGet("route/{routeId}")]
        public ActionResult<List<ProjectResponseContract>> GetProjectsByRouteId([FromRoute] int routeId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Forbid();
            var projects = projectService.GetProjectsByRouteId(routeId, userId);
            return Ok(projects);
        }

        [HttpGet("location/{locationId}")]
        public ActionResult<List<ProjectResponseContract>> GetProjectsByLocationId([FromRoute] int locationId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Forbid();
            var projects = projectService.GetProjectsByLocationId(locationId, userId);
            return Ok(projects);
        }

        [HttpPost]
        public ActionResult<ProjectResponseContract> CreateProject([FromBody] ProjectRequestContract projectRequest)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Forbid();
            var project = projectService.CreateProject(projectRequest, userId);
            return CreatedAtAction(nameof(GetProject), new { projectId = project.Id }, project);
        }


        [HttpPut("{projectId}")]
        public ActionResult<ProjectResponseContract> UpdateProject([FromRoute] int projectId, [FromBody] ProjectRequestContract projectRequest)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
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



        [HttpDelete("{projectId}")]
        public ActionResult DeleteProject([FromRoute] int projectId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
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
