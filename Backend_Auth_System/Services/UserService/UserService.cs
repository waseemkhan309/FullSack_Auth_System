using Backend_Auth_System.Models;
using Backend_Auth_System.Repository.User_Repo;

namespace Backend_Auth_System.Services.User
{
    public class UserService :IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository repository) {
            _userRepository = repository;
        }

        public Task<List<Users>> GetAllUsersService()
        {
            return _userRepository.GetAllUsersAsync();
        }

        //public Task<User> Get_User_By_EmailService(string email) { 
        //    return _userRepository.Get_User_By_Email(email);
        //}

    }
}
