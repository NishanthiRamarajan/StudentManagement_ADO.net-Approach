
namespace StudentManagement.API.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        public string SubjectCode { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public int Semester { get; set; }
    }
}
