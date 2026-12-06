using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagement.API.Controllers;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Controllers
{
    public class ProfileControllerTests
    {
        private readonly Mock<IPortalService> _portal = new();
        private readonly Mock<IStudentService> _students = new();
        private readonly ProfileController _controller;

        public ProfileControllerTests()
        {
            _controller = new ProfileController(_portal.Object, _students.Object);
        }

        [Fact]
        public async Task GetMe_UsesUserIdFromToken()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Student", userId: 12));
            var full = new FullProfileDto { Profile = new UserProfileDto { UserId = 12 } };
            _portal.Setup(p => p.GetMyProfileAsync(12)).ReturnsAsync(full);

            var result = await _controller.GetMe();

            Assert.Same(full, Assert.IsType<OkObjectResult>(result).Value);
        }

        [Fact]
        public async Task GetMe_ProfileMissing_ReturnsNotFound()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Student", userId: 12));
            _portal.Setup(p => p.GetMyProfileAsync(12)).ReturnsAsync((FullProfileDto?)null);

            Assert.IsType<NotFoundObjectResult>(await _controller.GetMe());
        }

        [Fact]
        public async Task GetMe_TokenWithoutUserId_ReturnsUnauthorized()
        {
            TestHelpers.SetUser(_controller, new System.Security.Claims.ClaimsPrincipal(
                new System.Security.Claims.ClaimsIdentity()));

            Assert.IsType<UnauthorizedObjectResult>(await _controller.GetMe());
        }

        [Fact]
        public async Task GetStudent_OtherStudentsProfile_IsForbiddenForStudents()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Student", userId: 5));
            _students.Setup(s => s.GetStudentByIdAsync(20))
                     .ReturnsAsync(new Student { StudentId = 20, UserId = 99 });

            var result = await _controller.GetStudent(20);

            Assert.IsType<ForbidResult>(result);
            _portal.Verify(p => p.GetStudentProfileAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetStudent_OwnProfile_IsAllowedForStudents()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Student", userId: 5));
            _students.Setup(s => s.GetStudentByIdAsync(20))
                     .ReturnsAsync(new Student { StudentId = 20, UserId = 5 });
            _portal.Setup(p => p.GetStudentProfileAsync(20)).ReturnsAsync(new FullProfileDto());

            Assert.IsType<OkObjectResult>(await _controller.GetStudent(20));
        }

        [Fact]
        public async Task GetStudent_Teacher_CanOpenAnyStudent()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Teacher", userId: 2));
            _portal.Setup(p => p.GetStudentProfileAsync(20)).ReturnsAsync(new FullProfileDto());

            Assert.IsType<OkObjectResult>(await _controller.GetStudent(20));
        }

        [Fact]
        public async Task GetStudent_InvalidId_ReturnsBadRequest()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Teacher"));

            Assert.IsType<BadRequestObjectResult>(await _controller.GetStudent(0));
        }

        [Fact]
        public async Task GetTeacher_Missing_ReturnsNotFound()
        {
            _portal.Setup(p => p.GetTeacherProfileAsync(77)).ReturnsAsync((FullProfileDto?)null);

            Assert.IsType<NotFoundObjectResult>(await _controller.GetTeacher(77));
        }
    }

    public class OverviewAndSearchControllerTests
    {
        private readonly Mock<IPortalService> _portal = new();

        [Fact]
        public async Task Overview_ReturnsOkWithData()
        {
            var overview = new OverviewDto { TotalStudents = 10 };
            _portal.Setup(p => p.GetOverviewAsync()).ReturnsAsync(overview);

            var result = await new OverviewController(_portal.Object).Get();

            Assert.Same(overview, Assert.IsType<OkObjectResult>(result).Value);
        }

        [Fact]
        public async Task Search_ReturnsOkWithHits()
        {
            var hits = new List<SearchHitDto> { new() { Type = "Subject", Title = "Data Structures" } };
            _portal.Setup(p => p.SearchAsync("data")).ReturnsAsync(hits);

            var result = await new SearchController(_portal.Object).Search("data");

            Assert.Same(hits, Assert.IsType<OkObjectResult>(result).Value);
        }

        [Fact]
        public async Task Search_NoQuery_ReturnsOkWithEmptyList()
        {
            _portal.Setup(p => p.SearchAsync(null)).ReturnsAsync(new List<SearchHitDto>());

            var result = await new SearchController(_portal.Object).Search(null);

            Assert.Empty(Assert.IsType<List<SearchHitDto>>(Assert.IsType<OkObjectResult>(result).Value));
        }
    }
}
