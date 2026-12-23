using Backend_Auth_System.DTOs;
using Backend_Auth_System.Models;
using Backend_Auth_System.Services.AuthService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend_Auth_System.Controllers
{
    [Route("api/v1/auth/")]
    [ApiController]
    public class AuthController : Controller
    {
        public readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("signUp")]
        public async Task<IActionResult> UserSignUp([FromBody] UserSignUpDTO userSignUpDTO)
        {
           
                var SignUpUserResult = await _authService.UserSignUp(userSignUpDTO);

                return Ok(ApiResponse<Users>.Ok(SignUpUserResult, "User account created successfully"));
           

        }
    }
}
