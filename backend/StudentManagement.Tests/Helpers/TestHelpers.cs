using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Tests.Helpers
{
    public static class TestHelpers
    {
        /// <summary>Reads a property of an anonymous response object.</summary>
        public static object? Prop(object? value, string name)
            => value?.GetType().GetProperty(name)?.GetValue(value);

        public static ClaimsPrincipal CreateUser(
            string role, int userId = 1, string email = "user@test.com")
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            }, "TestAuth");

            return new ClaimsPrincipal(identity);
        }

        public static void SetUser(ControllerBase controller, ClaimsPrincipal user)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }
    }
}
