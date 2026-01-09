using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs.User
{
    public class CreateUserDto
    {
        [Required]
        [MinLength(2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
