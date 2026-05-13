using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Authorize(Policy = "UserReadPolicy")]
    [Authorize(Roles = "Admin")]
    [Route("grade")]
    [ApiController]
    public class GradeController(IGradeService gradeService) : ControllerBase
    {
        /// <summary>
        /// Haalt een specifieke grade op basis van ID
        /// </summary>
        [HttpGet("{gradeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<GradeResponseContract> GetGrade([FromRoute] int gradeId)
        {
            var grade = gradeService.GetGrade(gradeId);
            if (grade is null) return NotFound();
            return Ok(grade);
        }

        /// <summary>
        /// Haalt alle grades op
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<GradeResponseContract> GetAllGrades()
        {
            var grades = gradeService.GetAllGrades();
            if (grades is null) return NotFound();
            return Ok(grades);
        }

        /// <summary>
        /// Creëert een nieuwe grade
        /// </summary>
        // Restrict creation of grades to admins
        [Authorize(Policy = "AdminWritePolicy")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<GradeResponseContract> CreateGrade([FromBody] GradeRequestContract gradeRequest)
        {
            var grade = gradeService.CreateGrade(gradeRequest);
            return CreatedAtAction(nameof(GetGrade), new { gradeId = grade.Id }, grade);
        }
    }
}
