using _8_module_DB_Work.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;


namespace _8_module_DB_Work.Data
{
    public class AdoNetUserRepository
    {
        private readonly string _connectionString;

        public AdoNetUserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        //Create
        public async Task<int> CreateUserAsync(User user)
        {
            const string sql = "INSERT INTO Users (UserName, Email) OUTPUT INSERTED.id VALUES (@UserName, @Email)";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = user.UserName;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = user.Email;

            await connection.OpenAsync();
            return (int)await command.ExecuteScalarAsync();
        }
        //Read
        public async Task<User?> GetUserByIdAsync(int id)
        {
            const string sql = "SELECT * FROM Users WHERE Id = @id";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if(await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32("Id"),
                    UserName = reader.GetString("UserName"),
                    Email = reader.GetString("Email")
                };
            }
            return null;
        }
        //Update
        public async Task<int> UpdateUserAsync(User user)
        {
            const string sql = "UPDATE Users set UserName = @UserName, Email = @Email WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = user.Id;
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = user.UserName;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = user.Email;

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }

        //Delete
        public async Task<int> DeleteUserAsync(int id)
        {
            const string sql = "DELETE FROM Users WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }


    }
}
