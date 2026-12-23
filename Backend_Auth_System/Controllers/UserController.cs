using Backend_Auth_System.Exceptions;
using Backend_Auth_System.Models;
using Backend_Auth_System.Services.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend_Auth_System.Controllers
{
    [Route("v1/api/")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }


        [HttpGet("users")]
        public async Task<IActionResult> GetAllUserController()
        {

            var users = await _service.GetAllUsersService();

            return Ok(ApiResponse<List<Users>>.Ok(users, "Users retrieved successfully"));
        }


        //[HttpGet("{email}")]
        //public async Task<ActionResult<ApiResponse<User>>> GetUserByEmail(string email)
        //{
        //    var user = await _service.Get_User_By_EmailService(email);

        //    if (user == null)
        //    {
        //        return NotFound(ApiResponse<User>.Fail("User not found", 404));
        //    }

        //    return Ok(ApiResponse<User>.Ok(user));
        //}


    }
}
