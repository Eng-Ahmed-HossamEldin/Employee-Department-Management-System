using Microsoft.AspNetCore.Identity;

namespace Company.PL.Models
{
    public class Users : IdentityUser
    {
        public String FullName { get; set; }
    }
}
