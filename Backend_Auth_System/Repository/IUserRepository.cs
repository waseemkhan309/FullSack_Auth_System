using Backend_Auth_System.Models;

namespace Backend_Auth_System.Repository
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();
    }
}
