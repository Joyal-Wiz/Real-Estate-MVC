using System.ComponentModel.DataAnnotations;

namespace Real_Estate.ViewModels.Auth
{
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
