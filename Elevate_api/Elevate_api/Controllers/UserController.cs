using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Elevate.api.Contracts.Requests;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;

namespace Elevate.Api.Controllers
{
    [Authorize]
    [Route("user")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpGet("{userId}")]
        public ActionResult<UserResponseContract> GetUser([FromRoute] int userId)
        {
            var user = userService.GetUser(userId);
            if (user is null) return NotFound();
            return Ok(user);
        }

        [HttpGet]
        public ActionResult<UserResponseContract> GetAllUsers()
        {
            var users = userService.GetAllUsers();
            if (users is null) return NotFound();
            return Ok(users);
        }

        [HttpPost]
        public ActionResult<UserResponseContract> CreateUser([FromBody] UserRequestContract userRequest)
        {
            var user = userService.CreateUser(userRequest);
            return CreatedAtAction(nameof(GetUser), new { userId = user.Id }, user);
        }
    }
}
