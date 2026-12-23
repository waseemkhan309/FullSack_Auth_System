using Backend_Auth_System.DTOs;
using Backend_Auth_System.Exceptions;
using Backend_Auth_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace Backend_Auth_System.Repository.User_Repo
{
    public class UserRepository : IUserRepository
    {
        public readonly string _connectionString;
        public UserRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("AuthDbConnection");
        }


        // Admin can see the list of users
        public async Task<List<Users>> GetAllUsersAsync()
        {
            List<Users> users = new List<Users>();
            string userSql = "Select * from tbl_User";
            try {

                using (SqlConnection sqlConn = new SqlConnection(_connectionString))
                {
                    await sqlConn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(userSql, sqlConn))
                    {
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {

                            while (await reader.ReadAsync())
                            {
                                users.Add(new Users
                                {
                                    User_KeyId = Guid.NewGuid(),
                                    User_Name = reader["User_Name"].ToString(),
                                    User_Email = reader["User_Email"].ToString(),
                                    User_Phone = reader["User_Phone"].ToString(),
                                    User_IsEmailVerified = Convert.ToBoolean(reader["User_IsEmailVerified"]),
                                    User_IsPhoneVerified = Convert.ToBoolean(reader["User_IsPhoneVerified"]),
                                    User_IsActive = Convert.ToBoolean(reader["User_IsActive"]),
                                    User_CreateAt = Convert.ToDateTime(reader["User_CreateAt"]),
                                    User_UpdatedAt = Convert.ToDateTime(reader["User_UpdatedAt"])
                                });
                            }
                        }
                    }
                }
            }catch (SqlException ex)
            {
                // ✅ wrap SQL errors — GlobalExceptionHandler catches this
                 throw new DatabaseException($"Error Occure: {ex.Message}");
            }
             return users;
        }


        // get user by email
        public async Task<Users?> Get_User_By_Email(string email)
        {
            var query = @"SELECT User_KeyId, User_Name, User_Email 
                  FROM tbl_User 
                  WHERE User_Email = @Email";

            try { 
                    using (var conn = new SqlConnection(_connectionString))
                    {
                        await conn.OpenAsync();
                        using (var comm = new SqlCommand(query, conn))
                        {
                            comm.Parameters.AddWithValue("@Email", email);

                            using (var reader = await comm.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    return new Users
                                    {
                                        User_KeyId = (Guid)reader["User_KeyId"],
                                        User_Name = reader["User_Name"].ToString(),
                                        User_Email = reader["User_Email"].ToString()
                                    };
                                }
                            }
                        }
                    }

             return null;

            }catch (SqlException ex)
            {
                    throw new DatabaseException($"Failed to retrieve user: {ex.Message}");
            }
        }


    }
}   

