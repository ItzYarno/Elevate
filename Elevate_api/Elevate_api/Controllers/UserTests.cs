using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Route("userTest")]
    [ApiController]
    [Authorize]
    [Authorize(Roles = "Admin")]
    public class UserTests : ControllerBase
    {
        [HttpGet]
        public ActionResult<string> getUserId()
        {
            string userId = User.FindFirst("sub")?.Value;
            return userId;
        }
    }
}
