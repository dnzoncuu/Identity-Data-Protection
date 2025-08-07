using Identity_Data_Protection.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity_Data_Protection.Context
{
    public class PatikaIdentityDb:IdentityDbContext<AppUser>
    {
        public PatikaIdentityDb(DbContextOptions<PatikaIdentityDb> options):base(options)
        {
            
        }
    }
}
