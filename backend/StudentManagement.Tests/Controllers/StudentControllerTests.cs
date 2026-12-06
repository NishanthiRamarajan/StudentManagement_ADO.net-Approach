using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Moq;
using StudentManagement.API.Controllers;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Controllers
{
    /// <summary>
    /// Controller tests: the service layer (which wraps the ADO.NET repository)
    /// is mocked with Moq, so no database is ever touched.
    /// </summary>
    public class StudentControllerTests
    {
        private readonly Mock<IStudentService> _service = new();
        private readonly StudentController _controller;

        public StudentControllerTests()
        {
            _controller = new StudentController(_service.Object);
        }

        private static CreateStudentDto ValidCreateDto() => new()
        {
            Name = "Asha",
            DOB = new DateTime(2004, 5, 10),
            Email = "asha@test.com",
            Password = "Password@123",
            RegisterNumber = "REG001",
            Department = "CSE",
            Year = 2
        };

        private static UpdateStudentDto ValidUpdateDto() => new()
        {
            Name = "Asha K",
            DOB = new DateTime(2004, 5, 10),
            Email = "asha@test.com",
            RegisterNumber = "REG001",
            Department = "CSE",
            Year = 3
        };

        // ---------------- READ ----------------

        [Fact]
        public async Task GetAllStudents_ReturnsOkWithStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new() { StudentId = 1, Name = "Asha" },
                new() { StudentId = 2, Name = "Ravi" }
            };
            _service.Setup(s => s.GetAllStudentsAsync()).ReturnsAsync(students);

            // Act
            var result = await _controller.GetAllStudents();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(students, ok.Value);
        }

        [Fact]
        public async Task GetAllStudents_NoRecords_ReturnsOkWithEmptyList()
        {
            _service.Setup(s => s.GetAllStudentsAsync()).ReturnsAsync(new List<Student>());

            var result = await _controller.GetAllStudents();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Empty(Assert.IsType<List<Student>>(ok.Value));
        }

        [Fact]
        public async Task GetStudentById_Existing_ReturnsOk()
        {
            var student = new Student { StudentId = 5, Name = "Asha" };
            _service.Setup(s => s.GetStudentByIdAsync(5)).ReturnsAsync(student);

            var result = await _controller.GetStudentById(5);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(student, ok.Value);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(9999)]
        public async Task GetStudentById_MissingOrInvalidId_ReturnsNotFound(int id)
        {
            _service.Setup(s => s.GetStudentByIdAsync(id)).ReturnsAsync((Student?)null);

            var result = await _controller.GetStudentById(id);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // ---------------- CREATE ----------------

        [Fact]
        public async Task CreateStudent_ValidDto_Returns201WithStudentId()
        {
            var dto = ValidCreateDto();
            _service.Setup(s => s.CreateStudentAsync(dto)).ReturnsAsync(10);

            var result = await _controller.CreateStudent(dto);

            var created = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, created.StatusCode);
            Assert.Equal(10, TestHelpers.Prop(created.Value, "studentId"));
            _service.Verify(s => s.CreateStudentAsync(dto), Times.Once);
        }

        [Theory]
        [InlineData(2601)]
        [InlineData(2627)]
        public async Task CreateStudent_DuplicateKey_Returns409Conflict(int sqlNumber)
        {
            // Exception handling: SqlException (duplicate email / register number)
            var dto = ValidCreateDto();
            _service.Setup(s => s.CreateStudentAsync(dto))
                    .ThrowsAsync(SqlExceptionFactory.Create(sqlNumber));

            var result = await _controller.CreateStudent(dto);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task CreateStudent_UnexpectedSqlError_IsNotSwallowedByController()
        {
            // Not a duplicate-key error -> bubbles up to the global exception middleware
            var dto = ValidCreateDto();
            _service.Setup(s => s.CreateStudentAsync(dto))
                    .ThrowsAsync(SqlExceptionFactory.Create(4060));

            await Assert.ThrowsAsync<SqlException>(() => _controller.CreateStudent(dto));
        }

        [Fact]
        public async Task CreateStudentByAdmin_Valid_Returns201WithTemporaryPassword()
        {
            var dto = new AdminCreateStudentDto
            {
                Name = "Ravi",
                DOB = new DateTime(2003, 1, 1),
                Email = "ravi@test.com",
                RegisterNumber = "REG002",
                Department = "ECE",
                Year = 1
            };
            _service.Setup(s => s.CreateStudentByAdminAsync(dto))
                    .ReturnsAsync((3, "Temp#Pass1"));

            var result = await _controller.CreateStudentByAdmin(dto);

            var created = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, created.StatusCode);
            Assert.Equal("Temp#Pass1", TestHelpers.Prop(created.Value, "temporaryPassword"));
        }

        // ---------------- UPDATE ----------------

        [Fact]
        public async Task UpdateStudent_Existing_ReturnsOk()
        {
            var dto = ValidUpdateDto();
            _service.Setup(s => s.UpdateStudentAsync(1, dto)).ReturnsAsync(true);

            var result = await _controller.UpdateStudent(1, dto);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task UpdateStudent_Missing_ReturnsNotFound()
        {
            var dto = ValidUpdateDto();
            _service.Setup(s => s.UpdateStudentAsync(99, dto)).ReturnsAsync(false);

            var result = await _controller.UpdateStudent(99, dto);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateStudent_DuplicateEmail_Returns409Conflict()
        {
            var dto = ValidUpdateDto();
            _service.Setup(s => s.UpdateStudentAsync(1, dto))
                    .ThrowsAsync(SqlExceptionFactory.Create(2627));

            var result = await _controller.UpdateStudent(1, dto);

            Assert.IsType<ConflictObjectResult>(result);
        }

        // ---------------- DELETE ----------------

        [Fact]
        public async Task DeleteStudent_Existing_ReturnsOk()
        {
            _service.Setup(s => s.DeleteStudentAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteStudent(1);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task DeleteStudent_Missing_ReturnsNotFound()
        {
            _service.Setup(s => s.DeleteStudentAsync(404)).ReturnsAsync(false);

            var result = await _controller.DeleteStudent(404);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
