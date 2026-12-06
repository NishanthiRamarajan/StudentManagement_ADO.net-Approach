
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public StudentRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // ==========================================
        // GET ALL STUDENTS
        // ==========================================
        public async Task<List<Student>> GetAllAsync()
        {
            var students = new List<Student>();

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT
                    s.StudentId,
                    s.UserId,
                    s.RegisterNumber,
                    s.Department,
                    s.Year,
                    u.Name,
                    u.Email
                FROM Students s
                INNER JOIN Users u ON s.UserId = u.UserId";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    RegisterNumber = reader.GetString(reader.GetOrdinal("RegisterNumber")),
                    Department = reader.GetString(reader.GetOrdinal("Department")),
                    Year = reader.GetInt32(reader.GetOrdinal("Year")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                });
            }

            return students;
        }

        // ==========================================
        // GET STUDENT BY ID
        // ==========================================
        public async Task<Student?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT
                    s.StudentId,
                    s.UserId,
                    s.RegisterNumber,
                    s.Department,
                    s.Year,
                    u.Name,
                    u.Email
                FROM Students s
                INNER JOIN Users u ON s.UserId = u.UserId
                WHERE s.StudentId = @StudentId";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Student
                {
                    StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    RegisterNumber = reader.GetString(reader.GetOrdinal("RegisterNumber")),
                    Department = reader.GetString(reader.GetOrdinal("Department")),
                    Year = reader.GetInt32(reader.GetOrdinal("Year")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };
            }

            return null;
        }

        // ==========================================
        // CREATE STUDENT (EXISTING CRUD)
        // ==========================================
        public async Task<int> CreateAsync(CreateStudentDto student)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string passwordHash =
                    BCrypt.Net.BCrypt.HashPassword(student.Password);

                string userQuery = @"
                    INSERT INTO Users
                        (Name, DOB, Email, PasswordHash, Role)
                    VALUES
                        (@Name, @DOB, @Email, @PasswordHash, @Role);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using var userCommand =
                    new SqlCommand(userQuery, connection, transaction);

                userCommand.Parameters.AddWithValue("@Name", student.Name);
                userCommand.Parameters.AddWithValue("@DOB", student.DOB.Date);
                userCommand.Parameters.AddWithValue("@Email", student.Email);
                userCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);
                userCommand.Parameters.AddWithValue("@Role", "Student");

                var userResult = await userCommand.ExecuteScalarAsync();

                if (userResult == null || userResult == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "Failed to retrieve the newly created User ID.");
                }

                int userId = Convert.ToInt32(userResult);

                string studentQuery = @"
                    INSERT INTO Students
                        (UserId, RegisterNumber, Department, Year)
                    VALUES
                        (@UserId, @RegisterNumber, @Department, @Year);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using var studentCommand =
                    new SqlCommand(studentQuery, connection, transaction);

                studentCommand.Parameters.AddWithValue("@UserId", userId);
                studentCommand.Parameters.AddWithValue(
                    "@RegisterNumber", student.RegisterNumber);
                studentCommand.Parameters.AddWithValue(
                    "@Department", student.Department);
                studentCommand.Parameters.AddWithValue("@Year", student.Year);

                var studentResult = await studentCommand.ExecuteScalarAsync();

                if (studentResult == null || studentResult == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "Failed to retrieve the newly created Student ID.");
                }

                int studentId = Convert.ToInt32(studentResult);

                await transaction.CommitAsync();

                return studentId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // ADMIN CREATES STUDENT WITH USER ACCOUNT
        // ==========================================
        public async Task<int> CreateStudentWithUserAsync(
            AdminCreateStudentDto student,
            string passwordHash)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                // Insert into Users table
                string userQuery = @"
                INSERT INTO Users
                (Name, DOB, Email, PasswordHash, Role, MustChangePassword)
                VALUES
                (@Name, @DOB, @Email, @PasswordHash, 'Student', 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT)";    

                int userId;

                using (var userCommand =
                    new SqlCommand(userQuery, connection, transaction))
                {
                    userCommand.Parameters.AddWithValue("@Name", student.Name);
                    userCommand.Parameters.AddWithValue("@DOB", student.DOB.Date);
                    userCommand.Parameters.AddWithValue("@Email", student.Email);
                    userCommand.Parameters.AddWithValue(
                        "@PasswordHash", passwordHash);

                    userId = Convert.ToInt32(
                        await userCommand.ExecuteScalarAsync());
                }

                // Insert into Students table
                string studentQuery = @"
                    INSERT INTO Students
                        (UserId, RegisterNumber, Department, Year)
                    OUTPUT INSERTED.StudentId
                    VALUES
                        (@UserId, @RegisterNumber, @Department, @Year)";

                int studentId;

                using (var studentCommand =
                    new SqlCommand(studentQuery, connection, transaction))
                {
                    studentCommand.Parameters.AddWithValue("@UserId", userId);
                    studentCommand.Parameters.AddWithValue(
                        "@RegisterNumber", student.RegisterNumber);
                    studentCommand.Parameters.AddWithValue(
                        "@Department", student.Department);
                    studentCommand.Parameters.AddWithValue(
                        "@Year", student.Year);

                    studentId = Convert.ToInt32(
                        await studentCommand.ExecuteScalarAsync());
                }

                await transaction.CommitAsync();

                return studentId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // UPDATE STUDENT
        // ==========================================
        public async Task<bool> UpdateAsync(int id, UpdateStudentDto student)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string userQuery = @"
                    UPDATE Users
                    SET
                        Name = @Name,
                        DOB = @DOB,
                        Email = @Email
                    WHERE UserId = (
                        SELECT UserId
                        FROM Students
                        WHERE StudentId = @StudentId
                    );

                    SELECT @@ROWCOUNT;";

                using var userCommand =
                    new SqlCommand(userQuery, connection, transaction);

                userCommand.Parameters.AddWithValue("@Name", student.Name);
                userCommand.Parameters.AddWithValue("@DOB", student.DOB.Date);
                userCommand.Parameters.AddWithValue("@Email", student.Email);
                userCommand.Parameters.AddWithValue("@StudentId", id);

                int userRows = Convert.ToInt32(
                    await userCommand.ExecuteScalarAsync());

                if (userRows == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                string studentQuery = @"
                    UPDATE Students
                    SET
                        RegisterNumber = @RegisterNumber,
                        Department = @Department,
                        Year = @Year
                    WHERE StudentId = @StudentId";

                using var studentCommand =
                    new SqlCommand(studentQuery, connection, transaction);

                studentCommand.Parameters.AddWithValue(
                    "@RegisterNumber", student.RegisterNumber);
                studentCommand.Parameters.AddWithValue(
                    "@Department", student.Department);
                studentCommand.Parameters.AddWithValue(
                    "@Year", student.Year);
                studentCommand.Parameters.AddWithValue("@StudentId", id);

                await studentCommand.ExecuteNonQueryAsync();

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
        // DELETE STUDENT
        // ==========================================
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string userQuery = @"
                    SELECT UserId
                    FROM Students
                    WHERE StudentId = @StudentId";

                using var userCommand =
                    new SqlCommand(userQuery, connection, transaction);

                userCommand.Parameters.AddWithValue("@StudentId", id);

                var userResult = await userCommand.ExecuteScalarAsync();

                if (userResult == null || userResult == DBNull.Value)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                int userId = Convert.ToInt32(userResult);

                string studentQuery = @"
                    DELETE FROM Students
                    WHERE StudentId = @StudentId";

                using var studentCommand =
                    new SqlCommand(studentQuery, connection, transaction);

                studentCommand.Parameters.AddWithValue("@StudentId", id);

                await studentCommand.ExecuteNonQueryAsync();

                string deleteUserQuery = @"
                    DELETE FROM Users
                    WHERE UserId = @UserId";

                using var deleteUserCommand =
                    new SqlCommand(deleteUserQuery, connection, transaction);

                deleteUserCommand.Parameters.AddWithValue("@UserId", userId);

                await deleteUserCommand.ExecuteNonQueryAsync();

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
