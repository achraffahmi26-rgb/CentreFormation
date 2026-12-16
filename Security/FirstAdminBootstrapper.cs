using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Security;

public static class FirstAdminBootstrapper
{
    public static async Task CreateFromEnvironmentAsync(IServiceProvider services)
    {
        var userName = RequiredEnvironmentVariable("CENTREFORMATION_ADMIN_USERNAME");
        var email = RequiredEnvironmentVariable("CENTREFORMATION_ADMIN_EMAIL");
        var password = RequiredEnvironmentVariable("CENTREFORMATION_ADMIN_PASSWORD");

        await using var scope = services.CreateAsyncScope();
        var scopedServices = scope.ServiceProvider;
        var userManager = scopedServices.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scopedServices.GetRequiredService<RoleManager<IdentityRole>>();
        var dbContext = scopedServices.GetRequiredService<ApplicationDbContext>();

        await IdentityRoleSeeder.EnsureRolesAsync(roleManager);

        if (await userManager.FindByNameAsync(userName) is not null
            || await userManager.FindByEmailAsync(email) is not null)
        {
            throw new InvalidOperationException("Un compte utilisant cet identifiant ou cette adresse e-mail existe déjà. Aucun rôle n'a été modifié.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            DisplayName = userName
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"La création du premier compte Admin a échoué : {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(user, AppRoles.Admin);
        if (!roleResult.Succeeded)
        {
            var errors = string.Join("; ", roleResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"L'attribution du rôle Admin a échoué : {errors}");
        }

        await transaction.CommitAsync();
    }

    private static string RequiredEnvironmentVariable(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException($"Définissez la variable d'environnement {name} pour créer le premier compte Admin.");
    }
}
