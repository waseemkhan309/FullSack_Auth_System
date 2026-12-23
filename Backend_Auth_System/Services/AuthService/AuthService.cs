using Backend_Auth_System.DTOs;
using Backend_Auth_System.Models;
using Backend_Auth_System.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Backend_Auth_System.Repository.Auth_Repo;
using Backend_Auth_System.Repository.User_Repo;
using Backend_Auth_System.Services.fd_EmailService;

namespace Backend_Auth_System.Services.AuthService
{
    public class AuthService : IAuthService 
    {
        private readonly IUserRepository _user_Repository;
        private readonly IAuthRepository _auth_Repository;
        private readonly IEmailService _email_Service;


        public AuthService(IUserRepository userRepo, IAuthRepository authRepo, IEmailService emailSer) { 
            _user_Repository = userRepo;
            _auth_Repository = authRepo;
            _email_Service = emailSer;
           
        }


        public async Task<Users> UserSignUp(UserSignUpDTO userSignUpDTO)
        {
            // validate user data
            if (userSignUpDTO == null || string.IsNullOrEmpty(userSignUpDTO.Email) || string.IsNullOrEmpty(userSignUpDTO.Password) || string.IsNullOrEmpty(userSignUpDTO.PhoneNumber) )
            {
                throw new ArgumentException("User Email and Password is required");
            }

            // check user exist with this email
            var user_exist = await _user_Repository.Get_User_By_Email(userSignUpDTO.Email);
            if (user_exist != null)
            {
                throw new EmailAlreadyExistsException();
            }

            // hash the user password
            // create new user
            var new_user = new Users
            {
                User_Name = userSignUpDTO.UserName,
                User_Email = userSignUpDTO.Email,
                User_Phone = userSignUpDTO.PhoneNumber,
                User_HashPassword = BCrypt.Net.BCrypt.HashPassword(userSignUpDTO.Password),
                User_IsActive = true,
                User_IsBlocked = false,
                User_CreateAt = DateTime.UtcNow,
                User_UpdatedAt = DateTime.UtcNow
            };

            // save user to database
            var created_user = await _auth_Repository.create_User(new_user);

            // send welcome email to user
            await _email_Service.fun_SendWelcomeEmailAsync(new_user.User_Email, new_user.User_Name);

            return created_user;

        }
    }
}
