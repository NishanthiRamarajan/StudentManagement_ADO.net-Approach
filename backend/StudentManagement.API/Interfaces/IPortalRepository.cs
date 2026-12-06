using StudentManagement.API.DTOs;

namespace StudentManagement.API.Interfaces
{
    public interface IPortalRepository
    {
        Task<UserProfileDto?> GetProfileByUserIdAsync(int userId);
        Task<UserProfileDto?> GetStudentProfileAsync(int studentId);
        Task<UserProfileDto?> GetTeacherProfileAsync(int teacherId);

        Task<List<SubjectBriefDto>> GetStudentSubjectsAsync(int studentId);
        Task<List<SubjectBriefDto>> GetTeacherSubjectsAsync(int teacherId);

        Task<List<PersonBriefDto>> GetMentorsOfStudentAsync(int studentId);
        Task<List<PersonBriefDto>> GetMenteesOfTeacherAsync(int teacherId);

        Task<OverviewDto> GetOverviewAsync();
        Task<List<SearchHitDto>> SearchAsync(string term);
    }

    public interface IPortalService
    {
        Task<FullProfileDto?> GetMyProfileAsync(int userId);
        Task<FullProfileDto?> GetStudentProfileAsync(int studentId);
        Task<FullProfileDto?> GetTeacherProfileAsync(int teacherId);
        Task<OverviewDto> GetOverviewAsync();
        Task<List<SearchHitDto>> SearchAsync(string? term);
    }
}
