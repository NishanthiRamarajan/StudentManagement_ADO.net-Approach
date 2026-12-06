
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class EnrollStudentDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }
    }
}
