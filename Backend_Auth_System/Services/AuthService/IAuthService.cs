using Backend_Auth_System.DTOs;
using Backend_Auth_System.Models;

namespace Backend_Auth_System.Services.AuthService
{
    public interface IAuthService
    {
        Task<Users> UserSignUp(UserSignUpDTO userSingUpDTOs);
        //public Task Sign_in(UserSingInDTOs userSingInDTOs);
    }
}
