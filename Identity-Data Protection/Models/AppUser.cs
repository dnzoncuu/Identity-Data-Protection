using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Identity_Data_Protection.Models
{
    public class AppUser:IdentityUser
    {
        [Required]
        public override string? Email { get => base.Email; set => base.Email = value; }
    }
}
