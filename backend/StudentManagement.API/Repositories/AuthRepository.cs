
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public AuthRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<LoginUser?> GetUserForLoginAsync(string email)
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = @"

            SELECT UserId, Name, Email, PasswordHash, Role,
                   MustChangePassword
            FROM Users
            WHERE Email = @Email";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", email);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new LoginUser
                {
                    UserId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    Role = reader.GetString(4),
                    MustChangePassword = reader.GetBoolean(5)
                };
            }

            return null;
        }


        public async Task<bool> UpdatePasswordAsync(
            int userId,
            string passwordHash)
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = @"
        UPDATE Users
        SET PasswordHash = @PasswordHash,
                 MustChangePassword = 0
        WHERE UserId = @UserId";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PasswordHash", passwordHash);
            command.Parameters.AddWithValue("@UserId", userId);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

    }
}
