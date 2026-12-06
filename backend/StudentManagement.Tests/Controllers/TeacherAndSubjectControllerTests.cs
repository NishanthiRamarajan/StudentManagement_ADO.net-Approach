using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagement.API.Controllers;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Controllers
{
    public class TeacherControllerTests
    {
        private readonly Mock<ITeacherService> _service = new();
        private readonly TeacherController _controller;

        public TeacherControllerTests()
        {
            _controller = new TeacherController(_service.Object);
        }

        [Fact]
        public async Task GetAllTeachers_ReturnsOk()
        {
            _service.Setup(s => s.GetAllTeachersAsync())
                    .ReturnsAsync(new List<Teacher> { new() { TeacherId = 1 } });

            var result = await _controller.GetAllTeachers();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Single(Assert.IsType<List<Teacher>>(ok.Value));
        }

        [Fact]
        public async Task GetTeacherById_Missing_ReturnsNotFound()
        {
            _service.Setup(s => s.GetTeacherByIdAsync(7)).ReturnsAsync((Teacher?)null);

            var result = await _controller.GetTeacherById(7);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CreateTeacher_Valid_Returns201()
        {
            var dto = new CreateTeacherDto
            {
                Name = "Meena",
                DOB = new DateTime(1985, 2, 2),
                Email = "meena@test.com",
                Password = "Password@123",
                EmployeeNumber = "EMP001",
                Department = "CSE"
            };
            _service.Setup(s => s.CreateTeacherAsync(dto)).ReturnsAsync(4);

            var result = await _controller.CreateTeacher(dto);

            var created = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, created.StatusCode);
            Assert.Equal(4, TestHelpers.Prop(created.Value, "teacherId"));
        }

        [Fact]
        public async Task CreateTeacher_DuplicateEmail_Returns409()
        {
            var dto = new CreateTeacherDto { Name = "Meena", Email = "dup@test.com" };
            _service.Setup(s => s.CreateTeacherAsync(dto))
                    .ThrowsAsync(SqlExceptionFactory.Create(2601));

            var result = await _controller.CreateTeacher(dto);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task DeleteTeacher_Missing_ReturnsNotFound()
        {
            _service.Setup(s => s.DeleteTeacherAsync(1)).ReturnsAsync(false);

            var result = await _controller.DeleteTeacher(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }

    public class SubjectsControllerTests
    {
        private readonly Mock<ISubjectService> _service = new();
        private readonly SubjectsController _controller;

        public SubjectsControllerTests()
        {
            _controller = new SubjectsController(_service.Object);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task GetSubjectById_InvalidId_ReturnsBadRequest(int id)
        {
            var result = await _controller.GetSubjectById(id);

            Assert.IsType<BadRequestObjectResult>(result);
            _service.Verify(s => s.GetSubjectByIdAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task CreateSubject_DuplicateCode_Returns409()
        {
            var dto = new CreateSubjectDto
            {
                SubjectCode = "CS101",
                SubjectName = "Intro",
                Department = "CSE",
                Semester = 1
            };
            _service.Setup(s => s.CreateSubjectAsync(dto))
                    .ThrowsAsync(SqlExceptionFactory.Create(2627));

            var result = await _controller.CreateSubject(dto);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task DeleteSubject_Existing_ReturnsOk()
        {
            _service.Setup(s => s.DeleteSubjectAsync(2)).ReturnsAsync(true);

            var result = await _controller.DeleteSubject(2);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
