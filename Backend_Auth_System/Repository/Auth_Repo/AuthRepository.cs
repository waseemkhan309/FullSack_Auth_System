using Backend_Auth_System.DTOs;
using Backend_Auth_System.Exceptions;
using Backend_Auth_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Backend_Auth_System.Repository.Auth_Repo;

namespace Backend_Auth_System.Repository.Auth_Repo
{
    public class AuthRepository : IAuthRepository
    {
        private readonly string _connectionString;

        public AuthRepository(IConfiguration config) {
            _connectionString = config.GetConnectionString("AuthDbConnection");
        }

        public async Task<Users> create_User(Users user)
        {
            var sqlQuery = @"
                INSERT INTO [dbo].[tbl_User]
                ([User_KeyId]
                ,[User_Name]
                ,[User_Email]
                ,[User_Phone]
                ,[User_IsEmailVerified]
                ,[User_IsPhoneVerified]
                ,[User_IsActive]
                ,[User_CreateAt]
                ,[User_UpdatedAt]
                ,[User_PasswordHash]
                ,[User_IsBlocked])
            VALUES
                (
                @User_KeyId,
                @User_Name
                ,@User_Email
                ,@User_Phone
                ,@User_IsEmailVerified
                ,@User_IsPhoneVerified
                ,@User_IsActive
                ,@User_CreateAt
                ,@User_UpdatedAt
                ,@User_PasswordHash
                ,@User_IsBlocked
            )";

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var sqlComm = new SqlCommand(sqlQuery,conn)) {
                    sqlComm.Parameters.AddWithValue("@User_KeyId", Guid.NewGuid());
                    sqlComm.Parameters.AddWithValue("@User_Name", user.User_Name);
                    sqlComm.Parameters.AddWithValue("@User_Email", user.User_Email);
                    sqlComm.Parameters.AddWithValue("@User_Phone", user.User_Phone ?? (object)DBNull.Value);
                    sqlComm.Parameters.AddWithValue("@User_IsEmailVerified", user.User_IsEmailVerified ?? (object)DBNull.Value);
                    sqlComm.Parameters.AddWithValue("@User_IsPhoneVerified", user.User_IsPhoneVerified ?? (object)DBNull.Value);
                    sqlComm.Parameters.AddWithValue("@User_IsActive", user.User_IsActive);
                    sqlComm.Parameters.AddWithValue("@User_CreateAt", user.User_CreateAt);
                    sqlComm.Parameters.AddWithValue("@User_UpdatedAt", user.User_UpdatedAt);
                    sqlComm.Parameters.AddWithValue("@User_PasswordHash", user.User_HashPassword);
                    sqlComm.Parameters.AddWithValue("@User_IsBlocked", user.User_IsBlocked ?? (object)DBNull.Value);

                    try 
                    {
                        await sqlComm.ExecuteNonQueryAsync();
                        return user;
                    }
                    catch (SqlException ex)
                    {
                        // Log the exception (not implemented here)
                        throw new DatabaseException($"An error occurred while creating the user -- {ex.Message}");
                    }

                }
            }
        }
        
    }
}
