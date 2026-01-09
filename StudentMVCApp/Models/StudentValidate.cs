using System.ComponentModel.DataAnnotations;

namespace StudentMVCApp.Models
{
    public class StudentValidate
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be at least 3 characters long")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Age is required")]
        [Range(11, 150, ErrorMessage = "Age must be greater than 10")]
        public int Age { get; set; }
    }
}
