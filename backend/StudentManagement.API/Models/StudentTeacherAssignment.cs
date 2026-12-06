
namespace StudentManagement.API.Models
{
    public class StudentTeacherAssignment
    {
        public int AssignmentId { get; set; }

        public int StudentId { get; set; }

        public int TeacherId { get; set; }

        public DateTime AssignedDate { get; set; }
    }
}
