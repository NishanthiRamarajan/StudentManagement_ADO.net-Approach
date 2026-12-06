using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repository;

    public DashboardService(IDashboardRepository repository)
    {
        _repository = repository;
    }

    public Task<DashboardSummary> GetSummaryAsync()
        => _repository.GetSummaryAsync();

    public Task<AttendanceSummary> GetAttendanceSummaryAsync()
        => _repository.GetAttendanceSummaryAsync();

    public Task<StudentOverview?> GetStudentOverviewAsync(int studentId)
        => _repository.GetStudentOverviewAsync(studentId);
}