
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin", Policy = "PasswordChanged")]
    public class DatabaseController : ControllerBase
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public DatabaseController(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using var command = new SqlCommand(
                "SELECT DB_NAME()", connection);

            var databaseName = await command.ExecuteScalarAsync();

            return Ok(new
            {
                message = "Database connected successfully!",
                database = databaseName
            });
        }
    }
}
