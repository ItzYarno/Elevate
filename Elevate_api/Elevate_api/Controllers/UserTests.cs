using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elevate.Api.Controllers
{
    [Route("userTest")]
    [ApiController]
    [Authorize]
    public class UserTests : ControllerBase
    {
        [HttpGet]
        public ActionResult<string> getUserId()
        {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId;
        }
    }
}
