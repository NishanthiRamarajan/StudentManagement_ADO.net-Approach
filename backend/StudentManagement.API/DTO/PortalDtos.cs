namespace StudentManagement.API.DTOs
{
    /// <summary>One person's core details (student, teacher or admin).</summary>
    public class UserProfileDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public int? StudentId { get; set; }
        public string? RegisterNumber { get; set; }
        public int? Year { get; set; }

        public int? TeacherId { get; set; }
        public string? EmployeeNumber { get; set; }

        public string? Department { get; set; }
    }

    public class SubjectBriefDto
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Semester { get; set; }
    }

    /// <summary>A mentor (for a student) or a mentee (for a teacher).</summary>
    public class PersonBriefDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? Number { get; set; }
    }

    public class FullProfileDto
    {
        public UserProfileDto Profile { get; set; } = new();
        public List<SubjectBriefDto> Subjects { get; set; } = new();
        public List<PersonBriefDto> Related { get; set; } = new();
    }

    public class NamedValueDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class OverviewDto
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalSubjects { get; set; }
        public int TotalExaminations { get; set; }
        public decimal AverageMarksPercentage { get; set; }
        public decimal AttendancePercentage { get; set; }
        public List<NamedValueDto> StudentsByDepartment { get; set; } = new();
        public List<NamedValueDto> AverageMarksBySubject { get; set; } = new();
    }

    public class SearchHitDto
    {
        public string Type { get; set; } = string.Empty;   // Student | Teacher | Subject
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
    }
}
