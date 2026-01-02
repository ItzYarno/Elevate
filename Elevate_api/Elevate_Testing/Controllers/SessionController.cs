using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
	[Route("session")]
	[ApiController]
	public class SessionController(ISessionService sessionService) : ControllerBase
	{
		[HttpGet("{sessionId}")]
		public ActionResult<SessionResponseContract> GetSession([FromRoute] int sessionId)
		{
			var session = sessionService.GetSession(sessionId, null);
			if (session is null) return NotFound();
			return Ok(session);
		}

		[HttpGet]
		public ActionResult<List<SessionResponseContract>> GetAllSessions()
		{
			var sessions = sessionService.GetAllSessions(null);
			return Ok(sessions);
		}

		[HttpGet("location/{climbLocationId}")]
		public ActionResult<List<SessionResponseContract>> GetSessionsByClimbLocationId([FromRoute] int climbLocationId)
		{
			var sessions = sessionService.GetSessionsByClimbLocationId(climbLocationId, null);
			return Ok(sessions);
		}

		[HttpPost]
		public ActionResult<SessionResponseContract> CreateSession([FromBody] SessionRequestContract sessionRequest)
		{
			var session = sessionService.CreateSession(sessionRequest, null);
			return CreatedAtAction(nameof(GetSession), new { sessionId = session.Id }, session);
		}

		[HttpPut("{sessionId}")]
		public ActionResult<SessionResponseContract> UpdateSession([FromRoute] int sessionId, [FromBody] SessionRequestContract sessionRequest)
		{
			try
			{
				var session = sessionService.UpdateSession(sessionId, sessionRequest, null);
				return Ok(session);
			}
			catch (Exception)
			{
				return NotFound();
			}
		}
	}
}
