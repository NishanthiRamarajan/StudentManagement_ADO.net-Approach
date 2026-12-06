using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Services
{
    public class PortalService : IPortalService
    {
        private const int MinSearchLength = 2;
        private const int MaxSearchLength = 100;

        private readonly IPortalRepository _repository;

        public PortalService(IPortalRepository repository)
        {
            _repository = repository;
        }

        public async Task<FullProfileDto?> GetMyProfileAsync(int userId)
            => await BuildAsync(await _repository.GetProfileByUserIdAsync(userId));

        public async Task<FullProfileDto?> GetStudentProfileAsync(int studentId)
            => await BuildAsync(await _repository.GetStudentProfileAsync(studentId));

        public async Task<FullProfileDto?> GetTeacherProfileAsync(int teacherId)
            => await BuildAsync(await _repository.GetTeacherProfileAsync(teacherId));

        public Task<OverviewDto> GetOverviewAsync()
            => _repository.GetOverviewAsync();

        public async Task<List<SearchHitDto>> SearchAsync(string? term)
        {
            string cleaned = (term ?? string.Empty).Trim();

            if (cleaned.Length < MinSearchLength)
                return new List<SearchHitDto>();

            if (cleaned.Length > MaxSearchLength)
                cleaned = cleaned.Substring(0, MaxSearchLength);

            return await _repository.SearchAsync(cleaned);
        }

        private async Task<FullProfileDto?> BuildAsync(UserProfileDto? profile)
        {
            if (profile == null)
                return null;

            var full = new FullProfileDto { Profile = profile };

            if (profile.StudentId.HasValue)
            {
                full.Subjects = await _repository.GetStudentSubjectsAsync(profile.StudentId.Value);
                full.Related = await _repository.GetMentorsOfStudentAsync(profile.StudentId.Value);
            }
            else if (profile.TeacherId.HasValue)
            {
                full.Subjects = await _repository.GetTeacherSubjectsAsync(profile.TeacherId.Value);
                full.Related = await _repository.GetMenteesOfTeacherAsync(profile.TeacherId.Value);
            }

            return full;
        }
    }
}
