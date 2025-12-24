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
            var project = projectService.GetProject(projectId);
            if (project is null) return NotFound();
            return Ok(project);
        }

        [HttpGet]
        public ActionResult<List<ProjectResponseContract>> GetAllProjects()
        {
            var projects = projectService.GetAllProjects();
            return Ok(projects);
        }

        [HttpGet("user/{userId}")]
        public ActionResult<List<ProjectResponseContract>> GetProjectsByUserId([FromRoute] int userId)
        {
            var projects = projectService.GetProjectsByUserId(userId);
            return Ok(projects);
        }

        [HttpGet("route/{routeId}")]
        public ActionResult<List<ProjectResponseContract>> GetProjectsByRouteId([FromRoute] int routeId)
        {
            var projects = projectService.GetProjectsByRouteId(routeId);
            return Ok(projects);
        }

        [HttpPost]
        public ActionResult<ProjectResponseContract> CreateProject([FromBody] ProjectRequestContract projectRequest)
        {
            var project = projectService.CreateProject(projectRequest);
            return CreatedAtAction(nameof(GetProject), new { projectId = project.Id }, project);
        }

        [HttpPut("{projectId}")]
        public ActionResult<ProjectResponseContract> UpdateProject([FromRoute] int projectId, [FromBody] ProjectRequestContract projectRequest)
        {
            try
            {
                var project = projectService.UpdateProject(projectId, projectRequest);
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
            try
            {
                projectService.DeleteProject(projectId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
