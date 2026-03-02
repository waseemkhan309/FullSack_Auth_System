using Backend_Auth_System.Models;

namespace Backend_Auth_System.Services
{
    public interface IUserService
    {
        Task<List<User>> GetAllUsersService();
    }
}
