
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public TeacherRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // ==========================================
        // GET ALL TEACHERS
        // ==========================================
        public async Task<List<Teacher>> GetAllAsync()
        {
            var teachers = new List<Teacher>();

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT t.TeacherId, t.UserId, t.EmployeeNumber,
                       t.Department, u.Name, u.Email
                FROM Teachers t
                INNER JOIN Users u ON t.UserId = u.UserId";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                teachers.Add(new Teacher
                {
                    TeacherId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    EmployeeNumber = reader.GetString(2),
                    Department = reader.GetString(3),
                    Name = reader.GetString(4),
                    Email = reader.GetString(5)
                });
            }

            return teachers;
        }

        // ==========================================
        // GET TEACHER BY ID
        // ==========================================
        public async Task<Teacher?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT t.TeacherId, t.UserId, t.EmployeeNumber,
                       t.Department, u.Name, u.Email
                FROM Teachers t
                INNER JOIN Users u ON t.UserId = u.UserId
                WHERE t.TeacherId = @TeacherId";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherId", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Teacher
                {
                    TeacherId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    EmployeeNumber = reader.GetString(2),
                    Department = reader.GetString(3),
                    Name = reader.GetString(4),
                    Email = reader.GetString(5)
                };
            }

            return null;
        }

        // ==========================================
        // CREATE TEACHER (EXISTING CRUD)
        // ==========================================
        public async Task<int> CreateAsync(CreateTeacherDto teacher)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction = (SqlTransaction)
                await connection.BeginTransactionAsync();

            try
            {
                string hashedPassword =
                    BCrypt.Net.BCrypt.HashPassword(teacher.Password);

                string userQuery = @"
                    INSERT INTO Users
                        (Name, DOB, Email, PasswordHash, Role)
                    VALUES
                        (@Name, @DOB, @Email, @PasswordHash, 'Teacher');

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int userId;

                using (var command = new SqlCommand(
                    userQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@Name", teacher.Name);
                    command.Parameters.AddWithValue("@DOB", teacher.DOB);
                    command.Parameters.AddWithValue("@Email", teacher.Email);
                    command.Parameters.AddWithValue(
                        "@PasswordHash", hashedPassword);

                    userId = Convert.ToInt32(
                        await command.ExecuteScalarAsync());
                }

                string teacherQuery = @"
                    INSERT INTO Teachers
                        (UserId, EmployeeNumber, Department)
                    VALUES
                        (@UserId, @EmployeeNumber, @Department);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int teacherId;

                using (var command = new SqlCommand(
                    teacherQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue(
                        "@EmployeeNumber", teacher.EmployeeNumber);
                    command.Parameters.AddWithValue(
                        "@Department", teacher.Department);

                    teacherId = Convert.ToInt32(
                        await command.ExecuteScalarAsync());
                }

                await transaction.CommitAsync();

                return teacherId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // ADMIN CREATES TEACHER WITH USER ACCOUNT
        // ==========================================
        public async Task<int> CreateTeacherWithUserAsync(
            AdminCreateTeacherDto teacher,
            string passwordHash)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction = (SqlTransaction)
                await connection.BeginTransactionAsync();

            try
            {
                // 1. Insert into Users table
                string userQuery = @"

                INSERT INTO Users
                    (Name, DOB, Email, PasswordHash, Role, MustChangePassword)
                VALUES
                    (@Name, @DOB, @Email, @PasswordHash, 'Teacher', 1);

                SELECT CAST(SCOPE_IDENTITY() AS INT)";
                   

                int userId;

                using (var userCommand = new SqlCommand(
                    userQuery, connection, transaction))
                {
                    userCommand.Parameters.AddWithValue("@Name", teacher.Name);
                    userCommand.Parameters.AddWithValue("@DOB", teacher.DOB.Date);
                    userCommand.Parameters.AddWithValue("@Email", teacher.Email);
                    userCommand.Parameters.AddWithValue(
                        "@PasswordHash", passwordHash);

                    userId = Convert.ToInt32(
                        await userCommand.ExecuteScalarAsync());
                }

                // 2. Insert into Teachers table
                string teacherQuery = @"
                    INSERT INTO Teachers
                        (UserId, EmployeeNumber, Department)
                    OUTPUT INSERTED.TeacherId
                    VALUES
                        (@UserId, @EmployeeNumber, @Department)";

                int teacherId;

                using (var teacherCommand = new SqlCommand(
                    teacherQuery, connection, transaction))
                {
                    teacherCommand.Parameters.AddWithValue("@UserId", userId);
                    teacherCommand.Parameters.AddWithValue(
                        "@EmployeeNumber", teacher.EmployeeNumber);
                    teacherCommand.Parameters.AddWithValue(
                        "@Department", teacher.Department);

                    teacherId = Convert.ToInt32(
                        await teacherCommand.ExecuteScalarAsync());
                }

                // 3. Commit transaction
                await transaction.CommitAsync();

                return teacherId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // UPDATE TEACHER
        // ==========================================
        public async Task<bool> UpdateAsync(
            int id, UpdateTeacherDto teacher)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction = (SqlTransaction)
                await connection.BeginTransactionAsync();

            try
            {
                int userId;

                string findQuery = @"
                    SELECT UserId FROM Teachers
                    WHERE TeacherId = @TeacherId";

                using (var command = new SqlCommand(
                    findQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@TeacherId", id);

                    var result = await command.ExecuteScalarAsync();

                    if (result == null || result == DBNull.Value)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    userId = Convert.ToInt32(result);
                }

                string userQuery = @"
                    UPDATE Users
                    SET Name = @Name, DOB = @DOB, Email = @Email
                    WHERE UserId = @UserId";

                using (var command = new SqlCommand(
                    userQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@Name", teacher.Name);
                    command.Parameters.AddWithValue("@DOB", teacher.DOB);
                    command.Parameters.AddWithValue("@Email", teacher.Email);
                    command.Parameters.AddWithValue("@UserId", userId);

                    await command.ExecuteNonQueryAsync();
                }

                string teacherQuery = @"
                    UPDATE Teachers
                    SET EmployeeNumber = @EmployeeNumber,
                        Department = @Department
                    WHERE TeacherId = @TeacherId";

                using (var command = new SqlCommand(
                    teacherQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@EmployeeNumber", teacher.EmployeeNumber);
                    command.Parameters.AddWithValue(
                        "@Department", teacher.Department);
                    command.Parameters.AddWithValue("@TeacherId", id);

                    await command.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // DELETE TEACHER
        // ==========================================
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction = (SqlTransaction)
                await connection.BeginTransactionAsync();

            try
            {
                int userId;

                string findQuery = @"
                    SELECT UserId FROM Teachers
                    WHERE TeacherId = @TeacherId";

                using (var command = new SqlCommand(
                    findQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@TeacherId", id);

                    var result = await command.ExecuteScalarAsync();

                    if (result == null || result == DBNull.Value)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    userId = Convert.ToInt32(result);
                }

                string deleteTeacherQuery = @"
                    DELETE FROM Teachers
                    WHERE TeacherId = @TeacherId";

                using (var command = new SqlCommand(
                    deleteTeacherQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@TeacherId", id);
                    await command.ExecuteNonQueryAsync();
                }

                string deleteUserQuery = @"
                    DELETE FROM Users
                    WHERE UserId = @UserId";

                using (var command = new SqlCommand(
                    deleteUserQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    await command.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
