using Real_Estate.Enums;
using System.ComponentModel.DataAnnotations;

namespace Real_Estate.ViewModels.Auth
{
    public class RegisterViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public UserRole Role { get; set; }
    }
}
