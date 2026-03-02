using Backend_Auth_System.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend_Auth_System.Controllers
{
    [Route("v1/api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }


        [HttpGet("get-all-users")]
        public async Task<IActionResult> GetAllUserController()
        {
            return Ok(await _service.GetAllUsersService());
        }


    }
}
