using Identity_Data_Protection.Dto;
using Identity_Data_Protection.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Data_Protection.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        public readonly UserManager<AppUser> _userManager;
        public readonly RoleManager<IdentityRole> _roleManager;

        public ValuesController(UserManager<AppUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        [HttpPost]
        public async Task<IActionResult> Post(RegisterUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
            };
           var result= await _userManager.CreateAsync(user,dto.Password);
            
            if (result.Succeeded)
            {
                return Ok(new { message = "Kayıt başarılı" });
            }
            else
            {
                return BadRequest(result.Errors);
            }
        }
    }
}
