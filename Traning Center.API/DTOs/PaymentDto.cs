using System.ComponentModel.DataAnnotations;

namespace Traning_Center.API.DTOs
{
    public class PaymentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Enrollment is required")]
        public int EnrollmentId { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
    }
}