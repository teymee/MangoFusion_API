using System.ComponentModel.DataAnnotations;

namespace MangoFusion_API.Models.DTO
{
    public class LoginRequestDTO
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

    }
}
