using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Route("Grade")]
    [ApiController]
    public class GradeController(IGradeService gradeService) : ControllerBase
    {
        [HttpGet("{gradeId}")]
        public ActionResult<GradeResponseContract> Getgrade([FromRoute] int gradeId)
        {
            var grade = gradeService.GetGrade(gradeId);
            if (grade is null) return NotFound();
            return Ok(grade);
        }

        [HttpGet]
        public ActionResult<GradeResponseContract> GetAllgrades()
        {
            var grades = gradeService.GetAllGrades();
            if (grades is null) return NotFound();
            return Ok(grades);
        }

        [HttpPost]
        public ActionResult<GradeResponseContract> Creategrade([FromBody] GradeRequestContract gradeRequest)
        {
            var grade = gradeService.CreateGrade(gradeRequest);
            return CreatedAtAction(nameof(Getgrade), new { gradeId = grade.Id }, grade);
        }
    }
}
