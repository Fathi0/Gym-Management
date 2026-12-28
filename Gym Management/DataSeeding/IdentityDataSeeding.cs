
using Gym_Management.Entites.Identity;
using Microsoft.AspNetCore.Identity;

namespace Gym_Management.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager )
        {
            if (!roleManager.Roles.Any())
            {
               await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01008078400"
                };
                var result =  await userManager.CreateAsync(superAdmin, "Asd@#123");
                if(result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "Admin");
                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "Desk@gym.com",
                    PhoneNumber = "01008078400"
                };
                result = await userManager.CreateAsync(admin, "Asd@#123");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
                var admin1 = new ApplicationUser()
                {
                    FirstName = "Belal",
                    LastName = "Elsadek",
                    UserName = "Belal",
                    Email = "blalsadek0@gmail.com",
                    PhoneNumber = "01008078300"
                };
                result = await userManager.CreateAsync(admin1, "Asd@#123");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin1, "Admin");
            }
        }
    }
}
