using Backend_Auth_System.DTOs;
using Backend_Auth_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend_Auth_System.Repository.Auth_Repo
{
    public interface IAuthRepository
    {
        // Task UserSignUp(UserSignUpDTO userSignUpDTO);
        Task<Users> create_User(Users user);
    }
}
