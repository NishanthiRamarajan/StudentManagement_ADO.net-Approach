using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using StudentManagement.API.Authentication;
using StudentManagement.API.Controllers;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Security
{
    public class OwnershipHelperTests
    {
        private readonly Mock<IStudentService> _students = new();

        [Fact]
        public async Task Student_AccessingOwnRecord_IsAllowed()
        {
            _students.Setup(s => s.GetStudentByIdAsync(10))
                     .ReturnsAsync(new Student { StudentId = 10, UserId = 5 });

            var allowed = await OwnershipHelper.CanAccessStudentAsync(
                TestHelpers.CreateUser("Student", userId: 5), 10, _students.Object);

            Assert.True(allowed);
        }

        [Fact]
        public async Task Student_AccessingAnotherStudent_IsDenied()
        {
            _students.Setup(s => s.GetStudentByIdAsync(11))
                     .ReturnsAsync(new Student { StudentId = 11, UserId = 99 });

            var allowed = await OwnershipHelper.CanAccessStudentAsync(
                TestHelpers.CreateUser("Student", userId: 5), 11, _students.Object);

            Assert.False(allowed);
        }

        [Fact]
        public async Task Student_AccessingMissingStudent_IsDenied()
        {
            _students.Setup(s => s.GetStudentByIdAsync(404)).ReturnsAsync((Student?)null);

            var allowed = await OwnershipHelper.CanAccessStudentAsync(
                TestHelpers.CreateUser("Student", userId: 5), 404, _students.Object);

            Assert.False(allowed);
        }

        [Fact]
        public async Task Student_WithInvalidUserIdClaim_IsDenied()
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "not-a-number"),
                new Claim(ClaimTypes.Role, "Student")
            }, "TestAuth");

            var allowed = await OwnershipHelper.CanAccessStudentAsync(
                new ClaimsPrincipal(identity), 1, _students.Object);

            Assert.False(allowed);
        }

        [Theory]
        [InlineData("Teacher")]
        [InlineData("Admin")]
        public async Task TeacherOrAdmin_CanAccessAnyStudent_WithoutLookup(string role)
        {
            var allowed = await OwnershipHelper.CanAccessStudentAsync(
                TestHelpers.CreateUser(role), 123, _students.Object);

            Assert.True(allowed);
            _students.Verify(s => s.GetStudentByIdAsync(It.IsAny<int>()), Times.Never);
        }
    }

    public class MarksControllerOwnershipTests
    {
        private readonly Mock<IMarksService> _marks = new();
        private readonly Mock<IStudentService> _students = new();
        private readonly MarksController _controller;

        public MarksControllerOwnershipTests()
        {
            _controller = new MarksController(_marks.Object, _students.Object);
        }

        [Fact]
        public async Task Student_ReadingOwnMarks_ReturnsOk()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Student", userId: 5));
            _students.Setup(s => s.GetStudentByIdAsync(10))
                     .ReturnsAsync(new Student { StudentId = 10, UserId = 5 });
            _marks.Setup(m => m.GetByStudentIdAsync(10)).ReturnsAsync(new List<Mark>());

            var result = await _controller.GetByStudentId(10);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Student_ReadingSomeoneElsesMarks_ReturnsForbid()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Student", userId: 5));
            _students.Setup(s => s.GetStudentByIdAsync(11))
                     .ReturnsAsync(new Student { StudentId = 11, UserId = 99 });

            var result = await _controller.GetByStudentId(11);

            Assert.IsType<ForbidResult>(result);
            _marks.Verify(m => m.GetByStudentIdAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Teacher_ReadingAnyStudentsMarks_ReturnsOk()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Teacher", userId: 2));
            _marks.Setup(m => m.GetByStudentIdAsync(11)).ReturnsAsync(new List<Mark>());

            var result = await _controller.GetByStudentId(11);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetByStudentId_InvalidId_ReturnsBadRequest()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Teacher"));

            var result = await _controller.GetByStudentId(0);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
