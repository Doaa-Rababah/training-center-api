using System.ComponentModel.DataAnnotations;

namespace Traning_Center.API.DTOs
{
    public class CourseDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

        [Range(1, 500, ErrorMessage = "Seats must be between 1 and 500")]
        public int MaxSeats { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Trainer is required")]
        public int TrainerId { get; set; }
    }
}