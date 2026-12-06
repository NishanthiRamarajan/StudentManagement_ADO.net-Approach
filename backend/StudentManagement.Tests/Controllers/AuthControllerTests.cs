using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using StudentManagement.API.Authentication;
using StudentManagement.API.Controllers;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _service = new();
        private readonly Mock<IPasswordResetService> _reset = new();
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "unit-test-signing-key-0123456789-abcdef",
                    ["Jwt:Issuer"] = "tests",
                    ["Jwt:Audience"] = "tests"
                })
                .Build();

            _controller = new AuthController(_service.Object, new TokenService(config), _reset.Object);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithJwt()
        {
            var user = new LoginUser { UserId = 1, Name = "Meena", Email = "m@test.com", Role = "Teacher" };
            _service.Setup(s => s.AuthenticateAsync(It.IsAny<LoginDto>())).ReturnsAsync(user);

            var result = await _controller.Login(new LoginDto { Email = "m@test.com", Password = "x" });

            var ok = Assert.IsType<OkObjectResult>(result);
            var token = Assert.IsType<string>(TestHelpers.Prop(ok.Value, "token"));
            Assert.Equal(3, token.Split('.').Length); // header.payload.signature
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            _service.Setup(s => s.AuthenticateAsync(It.IsAny<LoginDto>())).ReturnsAsync((LoginUser?)null);

            var result = await _controller.Login(new LoginDto { Email = "m@test.com", Password = "bad" });

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Register_Valid_Returns201()
        {
            var dto = new RegisterDto { Designation = "Student", Email = "a@test.com" };
            _service.Setup(s => s.RegisterAsync(dto)).ReturnsAsync((9, "Student"));

            var result = await _controller.Register(dto);

            var created = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, created.StatusCode);
            Assert.Equal("Student", TestHelpers.Prop(created.Value, "role"));
        }

        [Fact]
        public async Task Register_DuplicateEmail_Returns409()
        {
            var dto = new RegisterDto { Designation = "Student", Email = "dup@test.com" };
            _service.Setup(s => s.RegisterAsync(dto)).ThrowsAsync(SqlExceptionFactory.Create(2627));

            var result = await _controller.Register(dto);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Register_InvalidDesignation_Returns400()
        {
            var dto = new RegisterDto { Designation = "Admin" };
            _service.Setup(s => s.RegisterAsync(dto)).ThrowsAsync(new ArgumentException("bad designation"));

            var result = await _controller.Register(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ChangePassword_TokenWithoutEmail_ReturnsUnauthorized()
        {
            TestHelpers.SetUser(_controller, new ClaimsPrincipal(new ClaimsIdentity()));

            var result = await _controller.ChangePassword(new ChangePasswordDto());

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task ChangePassword_ServiceReturnsFalse_ReturnsBadRequest()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Teacher", email: "m@test.com"));
            _service.Setup(s => s.ChangePasswordAsync("m@test.com", It.IsAny<ChangePasswordDto>()))
                    .ReturnsAsync(false);

            var result = await _controller.ChangePassword(new ChangePasswordDto());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ChangePassword_ServiceReturnsTrue_ReturnsOk()
        {
            TestHelpers.SetUser(_controller, TestHelpers.CreateUser("Teacher", email: "m@test.com"));
            _service.Setup(s => s.ChangePasswordAsync("m@test.com", It.IsAny<ChangePasswordDto>()))
                    .ReturnsAsync(true);

            var result = await _controller.ChangePassword(new ChangePasswordDto());

            Assert.IsType<OkObjectResult>(result);
        }

        // ---------------- FORGOT / RESET PASSWORD ----------------

        [Fact]
        public async Task ForgotPassword_AlwaysAnswersOkWithTheSameMessage()
        {
            _reset.Setup(r => r.RequestResetAsync("known@test.com")).ReturnsAsync((string?)null);
            _reset.Setup(r => r.RequestResetAsync("unknown@test.com")).ReturnsAsync((string?)null);

            var known = Assert.IsType<OkObjectResult>(
                await _controller.ForgotPassword(new ForgotPasswordDto { Email = "known@test.com" }));
            var unknown = Assert.IsType<OkObjectResult>(
                await _controller.ForgotPassword(new ForgotPasswordDto { Email = "unknown@test.com" }));

            // nothing in the response tells an attacker which e-mails have an account
            Assert.Equal(TestHelpers.Prop(known.Value, "message"), TestHelpers.Prop(unknown.Value, "message"));
            Assert.Null(TestHelpers.Prop(known.Value, "developmentLink"));
        }

        [Fact]
        public async Task ForgotPassword_PassesTheLinkThroughWhenServiceReturnsOne()
        {
            _reset.Setup(r => r.RequestResetAsync("dev@test.com"))
                  .ReturnsAsync("http://localhost:4200/#!/reset-password?token=abc");

            var ok = Assert.IsType<OkObjectResult>(
                await _controller.ForgotPassword(new ForgotPasswordDto { Email = "dev@test.com" }));

            Assert.Equal("http://localhost:4200/#!/reset-password?token=abc",
                TestHelpers.Prop(ok.Value, "developmentLink"));
        }

        [Fact]
        public async Task ResetPassword_ValidToken_ReturnsOk()
        {
            _reset.Setup(r => r.ResetPasswordAsync("good-token", "NewPassword@1")).ReturnsAsync(true);

            var result = await _controller.ResetPassword(new ResetPasswordDto
            {
                Token = "good-token",
                NewPassword = "NewPassword@1",
                ConfirmNewPassword = "NewPassword@1"
            });

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task ResetPassword_InvalidOrExpiredToken_ReturnsBadRequest()
        {
            _reset.Setup(r => r.ResetPasswordAsync("bad-token", It.IsAny<string>())).ReturnsAsync(false);

            var result = await _controller.ResetPassword(new ResetPasswordDto
            {
                Token = "bad-token",
                NewPassword = "NewPassword@1",
                ConfirmNewPassword = "NewPassword@1"
            });

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
