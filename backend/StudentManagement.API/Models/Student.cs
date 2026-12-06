
namespace StudentManagement.API.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public int UserId { get; set; }
        public string RegisterNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Year { get; set; }

        // Retrieved from Users table
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
