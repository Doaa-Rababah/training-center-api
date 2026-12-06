using System.ComponentModel.DataAnnotations;

namespace Traning_Center.API.DTOs
{
    public class TrainerDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialty is required")]
        [StringLength(100)]
        public string Specialty { get; set; } = string.Empty;
    }
}