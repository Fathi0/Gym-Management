using Microsoft.AspNetCore.Identity;

namespace Gym_Management.Entites.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
