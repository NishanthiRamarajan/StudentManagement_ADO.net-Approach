namespace StudentManagement.API.Models;

public class StudentOverview
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int TotalAttendance { get; set; }
    public int PresentDays { get; set; }
    public decimal AttendancePercentage { get; set; }
    public int ExamsTaken { get; set; }
    public decimal AverageMarks { get; set; }
}