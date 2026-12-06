using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using StudentManagement.API.DTOs;
using StudentManagement.API.Middleware;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests.Security
{
    public class ExceptionHandlingMiddlewareTests
    {
        private static async Task<(int Status, string Message)> RunAsync(Exception? toThrow)
        {
            var context = new DefaultHttpContext
            {
                RequestServices = new ServiceCollection().AddLogging().BuildServiceProvider()
            };
            context.Response.Body = new MemoryStream();

            var middleware = new ExceptionHandlingMiddleware(
                _ => toThrow == null ? Task.CompletedTask : throw toThrow,
                NullLogger<ExceptionHandlingMiddleware>.Instance);

            await middleware.InvokeAsync(context);

            context.Response.Body.Position = 0;
            using var doc = await JsonDocument.ParseAsync(context.Response.Body);
            string message = doc.RootElement.TryGetProperty("message", out var m)
                ? m.GetString() ?? string.Empty
                : string.Empty;

            return (context.Response.StatusCode, message);
        }

        [Fact]
        public async Task UnexpectedException_Returns500Json()
        {
            var (status, message) = await RunAsync(new InvalidOperationException("boom"));

            Assert.Equal(500, status);
            Assert.False(string.IsNullOrWhiteSpace(message));
            Assert.DoesNotContain("boom", message); // internal details are not leaked
        }

        [Fact]
        public async Task DuplicateKeySqlException_Returns409()
        {
            var (status, _) = await RunAsync(SqlExceptionFactory.Create(2627));

            Assert.Equal(409, status);
        }

        [Fact]
        public async Task ForeignKeySqlException_Returns400()
        {
            var (status, _) = await RunAsync(SqlExceptionFactory.Create(547));

            Assert.Equal(400, status);
        }

        [Fact]
        public async Task OtherSqlException_Returns500()
        {
            var (status, _) = await RunAsync(SqlExceptionFactory.Create(4060));

            Assert.Equal(500, status);
        }
    }

    public class DtoValidationTests
    {
        private static List<ValidationResult> Validate(object model)
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
            return results;
        }

        [Fact]
        public void CreateStudentDto_Valid_PassesValidation()
        {
            var dto = new CreateStudentDto
            {
                Name = "Asha", DOB = new DateTime(2004, 1, 1), Email = "asha@test.com",
                Password = "Password@123", RegisterNumber = "R1", Department = "CSE", Year = 2
            };

            Assert.Empty(Validate(dto));
        }

        [Fact]
        public void CreateStudentDto_InvalidEmailShortPasswordBadYear_FailsValidation()
        {
            var dto = new CreateStudentDto
            {
                Name = "Asha", DOB = new DateTime(2004, 1, 1), Email = "not-an-email",
                Password = "short", RegisterNumber = "R1", Department = "CSE", Year = 9
            };

            var errors = Validate(dto).SelectMany(r => r.MemberNames).ToList();

            Assert.Contains("Email", errors);
            Assert.Contains("Password", errors);
            Assert.Contains("Year", errors);
        }

        [Fact]
        public void CreateStudentDto_MissingRequiredFields_FailsValidation()
        {
            var errors = Validate(new CreateStudentDto()).SelectMany(r => r.MemberNames).ToList();

            Assert.Contains("Name", errors);
            Assert.Contains("Email", errors);
            Assert.Contains("RegisterNumber", errors);
        }

        [Theory]
        [InlineData("Student", true)]
        [InlineData("Teacher", true)]
        [InlineData("Admin", false)]
        [InlineData("student", false)]
        [InlineData("", false)]
        public void RegisterDto_DesignationMustBeTeacherOrStudent(string designation, bool shouldBeValid)
        {
            var dto = new RegisterDto
            {
                Name = "Asha", DOB = new DateTime(2004, 1, 1), Designation = designation,
                Email = "asha@test.com", Password = "Password@123"
            };

            Assert.Equal(shouldBeValid, Validate(dto).Count == 0);
        }

        [Fact]
        public void ForgotPasswordDto_RequiresAValidEmail()
        {
            Assert.Empty(Validate(new ForgotPasswordDto { Email = "asha@test.com" }));
            Assert.NotEmpty(Validate(new ForgotPasswordDto { Email = "not-an-email" }));
            Assert.NotEmpty(Validate(new ForgotPasswordDto()));
        }

        [Fact]
        public void ResetPasswordDto_Valid_PassesValidation()
        {
            var dto = new ResetPasswordDto { Token = "t", NewPassword = "NewPassword@1", ConfirmNewPassword = "NewPassword@1" };

            Assert.Empty(Validate(dto));
        }

        [Fact]
        public void ResetPasswordDto_ShortMismatchedOrMissingValues_FailValidation()
        {
            var errors = Validate(new ResetPasswordDto { Token = "", NewPassword = "short", ConfirmNewPassword = "different" })
                .SelectMany(r => r.MemberNames).ToList();

            Assert.Contains("Token", errors);
            Assert.Contains("NewPassword", errors);
            Assert.Contains("ConfirmNewPassword", errors);
        }
    }
}
