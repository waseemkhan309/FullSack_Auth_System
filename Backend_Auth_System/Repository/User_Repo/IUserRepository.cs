using Backend_Auth_System.Models;

namespace Backend_Auth_System.Repository.User_Repo
{
    public interface IUserRepository
    {
        public Task<List<Users>> GetAllUsersAsync();
        public Task<Users> Get_User_By_Email(string email);
        
    }
}
