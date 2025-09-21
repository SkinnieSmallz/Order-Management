using System.ComponentModel.DataAnnotations;

namespace AngularDemoAPI.Models.DTOs
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
