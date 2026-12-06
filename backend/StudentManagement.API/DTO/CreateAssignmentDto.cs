
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateAssignmentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }
    }
}
