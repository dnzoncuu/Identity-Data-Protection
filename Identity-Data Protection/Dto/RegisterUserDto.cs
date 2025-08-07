using System.ComponentModel.DataAnnotations;

namespace Identity_Data_Protection.Dto
{
    public class RegisterUserDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
