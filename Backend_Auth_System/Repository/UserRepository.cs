using Backend_Auth_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Backend_Auth_System.Repository
{
    public class UserRepository : IUserRepository
    {
        public readonly string _connectionString;
        public UserRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("AuthDbConnection");
        }


        // Admin can see the list of users
        public async Task<List<User>> GetAllUsersAsync()
        {
            List<User> users = new List<User>();
            string userSql = "Select * from [tbl_User]";
            using (SqlConnection sqlConn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(userSql, sqlConn);
                await sqlConn.OpenAsync();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    users.Add(new User
                    {
                        User_KeyId = Convert.ToInt32(reader["User_KeyId"]),
                        User_Name = reader["User_Name"].ToString(),
                        User_Email = reader["User_Email"].ToString(),
                        User_Phone = reader["User_Phone"].ToString(),
                        User_IsEmailVerified = Convert.ToBoolean(reader["User_IsEmailVerified"]),
                        User_IsPhoneVerified = Convert.ToBoolean(reader["User_IsPhoneVerified"]),
                        User_VerifiedBy = reader["User_VerifiedBy"].ToString(),
                        User_IsActive = Convert.ToBoolean(reader["User_IsActive"]),
                        User_CreateAt = Convert.ToDateTime(reader["User_CreateAt"]),
                        User_UpdatedAt = Convert.ToDateTime(reader["User_UpdatedAt"])
                    });
                }
                return users;
            }
        }
    }
}   

