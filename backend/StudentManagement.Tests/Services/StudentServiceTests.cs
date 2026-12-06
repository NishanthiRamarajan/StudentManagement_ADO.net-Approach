using Moq;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.API.Services;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Services
{
    /// <summary>Service tests with the ADO.NET repository mocked by Moq.</summary>
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _repo = new();
        private readonly StudentService _service;

        public StudentServiceTests()
        {
            _service = new StudentService(_repo.Object);
        }

        [Fact]
        public async Task GetAllStudentsAsync_ReturnsRepositoryData()
        {
            var data = new List<Student> { new() { StudentId = 1 } };
            _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(data);

            var result = await _service.GetAllStudentsAsync();

            Assert.Same(data, result);
        }

        [Fact]
        public async Task CreateStudentAsync_DelegatesToRepositoryOnce()
        {
            var dto = new CreateStudentDto { Name = "Asha" };
            _repo.Setup(r => r.CreateAsync(dto)).ReturnsAsync(12);

            var id = await _service.CreateStudentAsync(dto);

            Assert.Equal(12, id);
            _repo.Verify(r => r.CreateAsync(dto), Times.Once);
        }

        [Fact]
        public async Task DeleteStudentAsync_RepositoryReturnsFalse_ReturnsFalse()
        {
            _repo.Setup(r => r.DeleteAsync(5)).ReturnsAsync(false);

            Assert.False(await _service.DeleteStudentAsync(5));
        }

        [Fact]
        public async Task UpdateStudentAsync_RepositoryThrowsSqlException_Propagates()
        {
            var dto = new UpdateStudentDto();
            _repo.Setup(r => r.UpdateAsync(1, dto))
                 .ThrowsAsync(SqlExceptionFactory.Create(2627));

            await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(
                () => _service.UpdateStudentAsync(1, dto));
        }

        [Fact]
        public async Task CreateStudentByAdminAsync_StoresOnlyBCryptHashOfTemporaryPassword()
        {
            string? savedHash = null;
            _repo.Setup(r => r.CreateStudentWithUserAsync(
                        It.IsAny<AdminCreateStudentDto>(), It.IsAny<string>()))
                 .Callback<AdminCreateStudentDto, string>((_, hash) => savedHash = hash)
                 .ReturnsAsync(5);

            var (studentId, tempPassword) = await _service.CreateStudentByAdminAsync(
                new AdminCreateStudentDto { Name = "Ravi" });

            Assert.Equal(5, studentId);
            Assert.False(string.IsNullOrWhiteSpace(tempPassword));
            Assert.NotNull(savedHash);
            Assert.NotEqual(tempPassword, savedHash);
            Assert.True(BCrypt.Net.BCrypt.Verify(tempPassword, savedHash));
        }
    }
}
