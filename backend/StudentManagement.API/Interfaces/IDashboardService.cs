using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync();
    Task<AttendanceSummary> GetAttendanceSummaryAsync();
    Task<StudentOverview?> GetStudentOverviewAsync(int studentId);
}