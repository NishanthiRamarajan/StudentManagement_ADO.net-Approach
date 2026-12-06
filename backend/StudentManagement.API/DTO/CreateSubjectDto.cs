
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateSubjectDto
    {
        [Required]
        [StringLength(20)]
        public string SubjectCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Range(1, 8)]
        public int Semester { get; set; }
    }
}
