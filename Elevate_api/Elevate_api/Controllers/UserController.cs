using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elevate_api.Controllers
{
    [Route("user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("{userId}")]
        public ActionResult<UserResponseContract> GetUser([FromRoute] int userId)
        {
            
        }
    }
}
