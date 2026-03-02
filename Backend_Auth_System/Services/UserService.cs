using Backend_Auth_System.Models;
using Backend_Auth_System.Repository;

namespace Backend_Auth_System.Services
{
    public class UserService :IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository repository) {
            _userRepository = repository;
        }

        public Task<List<User>> GetAllUsersService()
        {
            return _userRepository.GetAllUsersAsync();
        }

    }
}
