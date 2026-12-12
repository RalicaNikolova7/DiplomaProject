using KidsPrograms.Core.Constants;
using KidsPrograms.Data.Identity;
using Microsoft.AspNetCore.Identity;

namespace KidsPrograms.Data.Seed;

public static class OrganizerSeeder
{
    // Създава акаунт на организатор, ако още няма такъв
    public static async Task SeedOrganizerAsync(
        UserManager<ApplicationUser> userManager,
        string? email,
        string? password)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (await userManager.FindByEmailAsync(email) != null)
        {
            return;
        }

        var organizer = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "Главен",
            LastName = "Организатор"
        };

        var result = await userManager.CreateAsync(organizer, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                "; ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Could not create the organizer account: {errors}");
        }

        await userManager.AddToRoleAsync(organizer, Roles.Organizer);
    }
}