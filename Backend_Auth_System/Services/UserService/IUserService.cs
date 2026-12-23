using Backend_Auth_System.Models;

namespace Backend_Auth_System.Services.User
{
    public interface IUserService
    {
        Task<List<Users>> GetAllUsersService();

    }
}
