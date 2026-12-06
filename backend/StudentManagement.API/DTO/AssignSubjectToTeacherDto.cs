
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class AssignSubjectToTeacherDto
    {
        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }

        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }
    }
}
