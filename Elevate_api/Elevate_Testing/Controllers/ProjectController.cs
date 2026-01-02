using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
	[Route("project")]
	[ApiController]
	public class ProjectController(IProjectService projectService) : ControllerBase
	{
		[HttpGet("{projectId}")]
		public ActionResult<ProjectResponseContract> GetProject([FromRoute] int projectId)
		{
			var project = projectService.GetProject(projectId, null);
			if (project is null) return NotFound();
			return Ok(project);
		}

		[HttpGet]
		public ActionResult<List<ProjectResponseContract>> GetAllProjects()
		{
			var projects = projectService.GetAllProjects(null);
			return Ok(projects);
		}

		[HttpGet("user/me")]
		public ActionResult<List<ProjectResponseContract>> GetProjectsByUserId()
		{
			var projects = projectService.GetProjectsByUserId(0); // userId niet gebruikt
			return Ok(projects);
		}

		[HttpGet("route/{routeId}")]
		public ActionResult<List<ProjectResponseContract>> GetProjectsByRouteId([FromRoute] int routeId)
		{
			var projects = projectService.GetProjectsByRouteId(routeId, null);
			return Ok(projects);
		}

		[HttpPost]
		public ActionResult<ProjectResponseContract> CreateProject([FromBody] ProjectRequestContract projectRequest)
		{
			var project = projectService.CreateProject(projectRequest, null);
			return CreatedAtAction(nameof(GetProject), new { projectId = project.Id }, project);
		}
	}
}
