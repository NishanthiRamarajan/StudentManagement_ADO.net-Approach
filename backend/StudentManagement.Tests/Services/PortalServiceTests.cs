using Moq;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Services;

namespace StudentManagement.Tests.Services
{
    public class PortalServiceTests
    {
        private readonly Mock<IPortalRepository> _repo = new();
        private readonly PortalService _service;

        public PortalServiceTests()
        {
            _service = new PortalService(_repo.Object);
        }

        [Fact]
        public async Task GetMyProfile_Student_LoadsSubjectsAndMentors()
        {
            var profile = new UserProfileDto { UserId = 1, StudentId = 7, Role = "Student", Name = "Asha" };
            _repo.Setup(r => r.GetProfileByUserIdAsync(1)).ReturnsAsync(profile);
            _repo.Setup(r => r.GetStudentSubjectsAsync(7))
                 .ReturnsAsync(new List<SubjectBriefDto> { new() { SubjectCode = "CS101" } });
            _repo.Setup(r => r.GetMentorsOfStudentAsync(7))
                 .ReturnsAsync(new List<PersonBriefDto> { new() { Name = "Meena" } });

            var result = await _service.GetMyProfileAsync(1);

            Assert.NotNull(result);
            Assert.Same(profile, result!.Profile);
            Assert.Single(result.Subjects);
            Assert.Equal("Meena", result.Related[0].Name);
            _repo.Verify(r => r.GetTeacherSubjectsAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetMyProfile_Teacher_LoadsTaughtSubjectsAndMentees()
        {
            var profile = new UserProfileDto { UserId = 2, TeacherId = 3, Role = "Teacher" };
            _repo.Setup(r => r.GetProfileByUserIdAsync(2)).ReturnsAsync(profile);
            _repo.Setup(r => r.GetTeacherSubjectsAsync(3))
                 .ReturnsAsync(new List<SubjectBriefDto> { new(), new() });
            _repo.Setup(r => r.GetMenteesOfTeacherAsync(3))
                 .ReturnsAsync(new List<PersonBriefDto> { new() });

            var result = await _service.GetMyProfileAsync(2);

            Assert.Equal(2, result!.Subjects.Count);
            Assert.Single(result.Related);
            _repo.Verify(r => r.GetStudentSubjectsAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetMyProfile_Admin_HasNoSubjectsOrRelations()
        {
            _repo.Setup(r => r.GetProfileByUserIdAsync(9))
                 .ReturnsAsync(new UserProfileDto { UserId = 9, Role = "Admin" });

            var result = await _service.GetMyProfileAsync(9);

            Assert.Empty(result!.Subjects);
            Assert.Empty(result.Related);
        }

        [Fact]
        public async Task GetStudentProfile_Unknown_ReturnsNull()
        {
            _repo.Setup(r => r.GetStudentProfileAsync(404)).ReturnsAsync((UserProfileDto?)null);

            Assert.Null(await _service.GetStudentProfileAsync(404));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("a")]
        public async Task Search_TermTooShort_ReturnsEmptyWithoutQueryingDatabase(string? term)
        {
            var result = await _service.SearchAsync(term);

            Assert.Empty(result);
            _repo.Verify(r => r.SearchAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Search_ValidTerm_IsTrimmedAndPassedToRepository()
        {
            var hits = new List<SearchHitDto> { new() { Type = "Student", Title = "Asha" } };
            _repo.Setup(r => r.SearchAsync("asha")).ReturnsAsync(hits);

            var result = await _service.SearchAsync("  asha  ");

            Assert.Same(hits, result);
        }

        [Fact]
        public async Task Search_VeryLongTerm_IsTruncatedTo100Characters()
        {
            string? captured = null;
            _repo.Setup(r => r.SearchAsync(It.IsAny<string>()))
                 .Callback<string>(t => captured = t)
                 .ReturnsAsync(new List<SearchHitDto>());

            await _service.SearchAsync(new string('x', 500));

            Assert.Equal(100, captured!.Length);
        }

        [Fact]
        public async Task GetOverview_ReturnsRepositoryData()
        {
            var overview = new OverviewDto { TotalStudents = 4, AttendancePercentage = 88.5m };
            _repo.Setup(r => r.GetOverviewAsync()).ReturnsAsync(overview);

            var result = await _service.GetOverviewAsync();

            Assert.Equal(4, result.TotalStudents);
            Assert.Equal(88.5m, result.AttendancePercentage);
        }
    }
}
