using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Liubarski.UI.Data
{
    public class DbInit
    {
        public static async Task SeedData(WebApplication application)
        {
            using var scope = application.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var adminEmail = "admin@gmail.com";
            var user = await userManager.FindByEmailAsync(adminEmail);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, "123456");
                if (!createResult.Succeeded)
                {
                    // Если не удалось — пишем в лог, чтобы было видно, в чём дело
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger<DbInit>>();
                    logger.LogError("Не удалось создать администратора: {Errors}",
                        string.Join("; ", createResult.Errors.Select(e => e.Description)));
                    return;
                }

                var claim = new Claim(ClaimTypes.Role, "admin");
                await userManager.AddClaimAsync(user, claim);
            }
        }
    }
}