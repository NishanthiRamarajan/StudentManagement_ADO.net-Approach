using Microsoft.Data.SqlClient;
using Moq;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.API.Services;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IAuthRepository> _auth = new();
        private readonly Mock<IStudentRepository> _students = new();
        private readonly Mock<ITeacherRepository> _teachers = new();
        private readonly AuthService _service;

        private const string Password = "Password@123";

        public AuthServiceTests()
        {
            _service = new AuthService(_auth.Object, _students.Object, _teachers.Object);
        }

        private static LoginUser MakeUser(string role = "Teacher") => new()
        {
            UserId = 1,
            Name = "Meena",
            Email = "meena@test.com",
            Role = role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password)
        };

        // ---------------- LOGIN ----------------

        [Fact]
        public async Task Authenticate_CorrectPassword_ReturnsUser()
        {
            var user = MakeUser();
            _auth.Setup(a => a.GetUserForLoginAsync(user.Email)).ReturnsAsync(user);

            var result = await _service.AuthenticateAsync(
                new LoginDto { Email = user.Email, Password = Password });

            Assert.Same(user, result);
        }

        [Fact]
        public async Task Authenticate_WrongPassword_ReturnsNull()
        {
            var user = MakeUser();
            _auth.Setup(a => a.GetUserForLoginAsync(user.Email)).ReturnsAsync(user);

            var result = await _service.AuthenticateAsync(
                new LoginDto { Email = user.Email, Password = "wrong-password" });

            Assert.Null(result);
        }

        [Fact]
        public async Task Authenticate_UnknownEmail_ReturnsNull()
        {
            _auth.Setup(a => a.GetUserForLoginAsync("nobody@test.com"))
                 .ReturnsAsync((LoginUser?)null);

            var result = await _service.AuthenticateAsync(
                new LoginDto { Email = "nobody@test.com", Password = Password });

            Assert.Null(result);
        }

        // ---------------- CHANGE PASSWORD ----------------

        [Fact]
        public async Task ChangePassword_CorrectCurrentPassword_SavesNewHash()
        {
            var user = MakeUser();
            string? savedHash = null;
            _auth.Setup(a => a.GetUserForLoginAsync(user.Email)).ReturnsAsync(user);
            _auth.Setup(a => a.UpdatePasswordAsync(user.UserId, It.IsAny<string>()))
                 .Callback<int, string>((_, hash) => savedHash = hash)
                 .ReturnsAsync(true);

            var ok = await _service.ChangePasswordAsync(user.Email, new ChangePasswordDto
            {
                CurrentPassword = Password,
                NewPassword = "NewPassword@456",
                ConfirmNewPassword = "NewPassword@456"
            });

            Assert.True(ok);
            Assert.True(BCrypt.Net.BCrypt.Verify("NewPassword@456", savedHash));
        }

        [Fact]
        public async Task ChangePassword_WrongCurrentPassword_ReturnsFalseAndDoesNotUpdate()
        {
            var user = MakeUser();
            _auth.Setup(a => a.GetUserForLoginAsync(user.Email)).ReturnsAsync(user);

            var ok = await _service.ChangePasswordAsync(user.Email, new ChangePasswordDto
            {
                CurrentPassword = "not-the-password",
                NewPassword = "NewPassword@456"
            });

            Assert.False(ok);
            _auth.Verify(a => a.UpdatePasswordAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ChangePassword_UnknownUser_ReturnsFalse()
        {
            _auth.Setup(a => a.GetUserForLoginAsync("ghost@test.com"))
                 .ReturnsAsync((LoginUser?)null);

            var ok = await _service.ChangePasswordAsync("ghost@test.com", new ChangePasswordDto());

            Assert.False(ok);
        }

        // ---------------- REGISTER ----------------

        [Fact]
        public async Task Register_Student_CreatesStudentWithGeneratedRegisterNumber()
        {
            CreateStudentDto? captured = null;
            _students.Setup(r => r.CreateAsync(It.IsAny<CreateStudentDto>()))
                     .Callback<CreateStudentDto>(d => captured = d)
                     .ReturnsAsync(21);

            var (id, role) = await _service.RegisterAsync(new RegisterDto
            {
                Name = "Asha",
                DOB = new DateTime(2004, 1, 1),
                Designation = "Student",
                Email = "asha@test.com",
                Password = Password
            });

            Assert.Equal(21, id);
            Assert.Equal("Student", role);
            Assert.NotNull(captured);
            Assert.StartsWith("STU", captured!.RegisterNumber);
            Assert.Equal("General", captured.Department);
            Assert.Equal(1, captured.Year);
            _teachers.Verify(r => r.CreateAsync(It.IsAny<CreateTeacherDto>()), Times.Never);
        }

        [Fact]
        public async Task Register_Teacher_CreatesTeacherUsingSuppliedValues()
        {
            CreateTeacherDto? captured = null;
            _teachers.Setup(r => r.CreateAsync(It.IsAny<CreateTeacherDto>()))
                     .Callback<CreateTeacherDto>(d => captured = d)
                     .ReturnsAsync(8);

            var (id, role) = await _service.RegisterAsync(new RegisterDto
            {
                Name = "Meena",
                DOB = new DateTime(1985, 1, 1),
                Designation = "Teacher",
                Email = "meena@test.com",
                Password = Password,
                EmployeeNumber = "EMP777",
                Department = "Maths"
            });

            Assert.Equal(8, id);
            Assert.Equal("Teacher", role);
            Assert.Equal("EMP777", captured!.EmployeeNumber);
            Assert.Equal("Maths", captured.Department);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("")]
        [InlineData("teacher ")]
        public async Task Register_InvalidDesignation_ThrowsAndCreatesNothing(string designation)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _service.RegisterAsync(
                new RegisterDto { Designation = designation, Email = "x@test.com" }));

            _students.Verify(r => r.CreateAsync(It.IsAny<CreateStudentDto>()), Times.Never);
            _teachers.Verify(r => r.CreateAsync(It.IsAny<CreateTeacherDto>()), Times.Never);
        }

        [Fact]
        public async Task Register_DuplicateEmail_SqlExceptionPropagates()
        {
            _students.Setup(r => r.CreateAsync(It.IsAny<CreateStudentDto>()))
                     .ThrowsAsync(SqlExceptionFactory.Create(2627));

            await Assert.ThrowsAsync<SqlException>(() => _service.RegisterAsync(
                new RegisterDto { Designation = "Student", Email = "dup@test.com" }));
        }

        [Fact]
        public async Task Register_Null_ThrowsArgumentNullException()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _service.RegisterAsync(null!));
        }
    }
}
