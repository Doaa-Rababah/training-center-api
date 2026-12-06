using System.ComponentModel.DataAnnotations;

namespace Traning_Center.API.DTOs
{
    public class AttendanceDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Enrollment is required")]
        public int EnrollmentId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public bool IsPresent { get; set; }
    }
}