using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StudentManagement.API.Authentication;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.API.Services;

namespace StudentManagement.Tests.Services
{
    internal static class ResetTestSupport
    {
        public const string Key = "unit-test-signing-key-0123456789-abcdef";

        public static IConfiguration Config() => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Key,
                ["Jwt:Issuer"] = "tests",
                ["Jwt:Audience"] = "tests",
                ["Frontend:BaseUrl"] = "https://portal.example/app/"
            })
            .Build();

        public static LoginUser User(string passwordHash = "old-hash") => new()
        {
            UserId = 4,
            Name = "Asha",
            Email = "asha@test.com",
            Role = "Student",
            PasswordHash = passwordHash
        };
    }

    public class PasswordResetTokenServiceTests
    {
        private readonly PasswordResetTokenService _tokens = new(ResetTestSupport.Config());

        [Fact]
        public void CreateThenValidate_ReturnsTheEmailAndStamp()
        {
            var user = ResetTestSupport.User();

            var claims = _tokens.Validate(_tokens.Create(user));

            Assert.NotNull(claims);
            Assert.Equal("asha@test.com", claims!.Email);
            Assert.Equal(_tokens.CreateStamp("old-hash"), claims.Stamp);
        }

        [Fact]
        public void Stamp_ChangesWhenThePasswordHashChanges()
        {
            Assert.NotEqual(_tokens.CreateStamp("old-hash"), _tokens.CreateStamp("new-hash"));
            Assert.Equal(_tokens.CreateStamp("same"), _tokens.CreateStamp("same"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("not.a.jwt")]
        public void Validate_EmptyOrGarbage_ReturnsNull(string? token)
        {
            Assert.Null(_tokens.Validate(token));
        }

        [Fact]
        public void Validate_TamperedPayload_ReturnsNull()
        {
            string[] parts = _tokens.Create(ResetTestSupport.User()).Split('.');
            char flipped = parts[1][5] == 'a' ? 'b' : 'a';
            parts[1] = parts[1].Substring(0, 5) + flipped + parts[1].Substring(6);

            Assert.Null(_tokens.Validate(string.Join('.', parts)));
        }

        [Fact]
        public void Validate_TokenSignedWithAnotherKey_ReturnsNull()
        {
            var otherConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = "a-completely-different-key-9876543210-xyz" })
                .Build();
            string foreign = new PasswordResetTokenService(otherConfig).Create(ResetTestSupport.User());

            Assert.Null(_tokens.Validate(foreign));
        }

        [Fact]
        public void Validate_ExpiredToken_ReturnsNull()
        {
            string expired = _tokens.Create(ResetTestSupport.User(), TimeSpan.FromMinutes(-5));

            Assert.Null(_tokens.Validate(expired));
        }

        [Fact]
        public void Validate_ALoginJwt_IsNotAcceptedAsAResetToken()
        {
            string loginToken = new TokenService(ResetTestSupport.Config())
                .GenerateToken(4, "Asha", "asha@test.com", "Student");

            Assert.Null(_tokens.Validate(loginToken));
        }
    }

    public class PasswordResetServiceTests
    {
        private readonly Mock<IAuthRepository> _auth = new();
        private readonly Mock<IEmailSender> _email = new();
        private readonly PasswordResetTokenService _tokens = new(ResetTestSupport.Config());

        public PasswordResetServiceTests()
        {
            _email.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                  .Returns(Task.CompletedTask);
        }

        private PasswordResetService CreateService(string environment = "Development", bool realEmail = false)
        {
            var env = new Mock<IHostEnvironment>();
            env.Setup(e => e.EnvironmentName).Returns(environment);
            _email.Setup(e => e.DeliversRealEmail).Returns(realEmail);

            return new PasswordResetService(
                _auth.Object, _tokens, _email.Object, ResetTestSupport.Config(),
                env.Object, NullLogger<PasswordResetService>.Instance);
        }

        // ---------------- request a reset ----------------

        [Fact]
        public async Task Request_UnknownEmail_SendsNothingAndRevealsNothing()
        {
            _auth.Setup(a => a.GetUserForLoginAsync("ghost@test.com")).ReturnsAsync((LoginUser?)null);

            var link = await CreateService().RequestResetAsync("ghost@test.com");

            Assert.Null(link);
            _email.Verify(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Request_BlankEmail_DoesNotTouchTheDatabase(string email)
        {
            Assert.Null(await CreateService().RequestResetAsync(email));

            _auth.Verify(a => a.GetUserForLoginAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Request_KnownEmail_SendsOneMailContainingAWorkingLink()
        {
            string? sentTo = null, body = null;
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(ResetTestSupport.User());
            _email.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                  .Callback<string, string, string>((to, _, b) => { sentTo = to; body = b; })
                  .Returns(Task.CompletedTask);

            await CreateService().RequestResetAsync("  asha@test.com ");

            _email.Verify(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            Assert.Equal("asha@test.com", sentTo);
            Assert.Contains("https://portal.example/app/#!/reset-password?token=", body);
        }

        [Fact]
        public async Task Request_InDevelopmentWithoutRealEmail_ReturnsTheLinkForLocalTesting()
        {
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(ResetTestSupport.User());

            var link = await CreateService("Development", realEmail: false).RequestResetAsync("asha@test.com");

            Assert.StartsWith("https://portal.example/app/#!/reset-password?token=", link);
        }

        [Theory]
        [InlineData("Production", false)]
        [InlineData("Production", true)]
        [InlineData("Development", true)]
        public async Task Request_NeverReturnsTheLinkExceptInDevelopmentWithoutRealEmail(string environment, bool realEmail)
        {
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(ResetTestSupport.User());

            var link = await CreateService(environment, realEmail).RequestResetAsync("asha@test.com");

            Assert.Null(link);
        }

        [Fact]
        public async Task Request_WhenTheMailServerFails_DoesNotThrow()
        {
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(ResetTestSupport.User());
            _email.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                  .ThrowsAsync(new InvalidOperationException("SMTP down"));

            var link = await CreateService("Production", realEmail: true).RequestResetAsync("asha@test.com");

            Assert.Null(link);
        }

        // ---------------- use the token ----------------

        [Fact]
        public async Task Reset_ValidToken_SavesABCryptHashOfTheNewPassword()
        {
            var user = ResetTestSupport.User("old-hash");
            string? savedHash = null;
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(user);
            _auth.Setup(a => a.UpdatePasswordAsync(4, It.IsAny<string>()))
                 .Callback<int, string>((_, h) => savedHash = h)
                 .ReturnsAsync(true);

            bool ok = await CreateService().ResetPasswordAsync(_tokens.Create(user), "NewPassword@1");

            Assert.True(ok);
            Assert.NotEqual("NewPassword@1", savedHash);
            Assert.True(BCrypt.Net.BCrypt.Verify("NewPassword@1", savedHash));
        }

        [Fact]
        public async Task Reset_InvalidToken_ReturnsFalseAndChangesNothing()
        {
            bool ok = await CreateService().ResetPasswordAsync("garbage", "NewPassword@1");

            Assert.False(ok);
            _auth.Verify(a => a.UpdatePasswordAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Reset_TokenUsedAlready_IsRejected()
        {
            // token was issued while the hash was "old-hash"; the password has changed since
            string token = _tokens.Create(ResetTestSupport.User("old-hash"));
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com"))
                 .ReturnsAsync(ResetTestSupport.User("hash-after-first-reset"));

            bool ok = await CreateService().ResetPasswordAsync(token, "AnotherPassword@2");

            Assert.False(ok);
            _auth.Verify(a => a.UpdatePasswordAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Reset_ExpiredToken_IsRejected()
        {
            var user = ResetTestSupport.User();
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(user);
            string expired = _tokens.Create(user, TimeSpan.FromMinutes(-5));

            Assert.False(await CreateService().ResetPasswordAsync(expired, "NewPassword@1"));
        }

        [Fact]
        public async Task Reset_AccountNoLongerExists_ReturnsFalse()
        {
            string token = _tokens.Create(ResetTestSupport.User());
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync((LoginUser?)null);

            Assert.False(await CreateService().ResetPasswordAsync(token, "NewPassword@1"));
        }

        [Fact]
        public async Task Reset_DatabaseUpdateFails_ReturnsFalse()
        {
            var user = ResetTestSupport.User();
            _auth.Setup(a => a.GetUserForLoginAsync("asha@test.com")).ReturnsAsync(user);
            _auth.Setup(a => a.UpdatePasswordAsync(4, It.IsAny<string>())).ReturnsAsync(false);

            Assert.False(await CreateService().ResetPasswordAsync(_tokens.Create(user), "NewPassword@1"));
        }

        [Fact]
        public async Task Reset_BlankPassword_ReturnsFalseWithoutLookingAnythingUp()
        {
            bool ok = await CreateService().ResetPasswordAsync(_tokens.Create(ResetTestSupport.User()), "  ");

            Assert.False(ok);
            _auth.Verify(a => a.GetUserForLoginAsync(It.IsAny<string>()), Times.Never);
        }
    }
}
