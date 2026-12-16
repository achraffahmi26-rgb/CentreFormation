using System.Text.RegularExpressions;
using CentreFormation.Data;
using CentreFormation.Models;
using CentreFormation.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CentreFormation.Tests;

/// <summary>
/// Démarre l'application complète sur une base SQLite temporaire et isolée.
/// Les comptes créés ici sont des comptes de test locaux, sans aucun secret réel.
/// </summary>
public sealed class CentreFormationFactory : WebApplicationFactory<Program>
{
    public const string MotDePasseTest = "Test!Passw0rd#2026";
    public const string AdminUserName = "admin-test";
    public const string EmployeUserName = "employe-test";

    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"centreformation-tests-{Guid.NewGuid():N}.db");

    private bool _utilisateursCrees;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={_dbPath}",
                ["SeedDemoData"] = "false"
            });
        });
    }

    public HttpClient CreerClient() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false,
        HandleCookies = true
    });

    public async Task<HttpClient> CreerClientConnecteAsync(string userName)
    {
        await AssurerUtilisateursAsync();
        var client = CreerClient();
        var token = await RecupererJetonAntifalsificationAsync(client, "/Account/Login");
        var reponse = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = userName,
                ["Input.Password"] = MotDePasseTest,
                ["Input.RememberMe"] = "false",
                ["__RequestVerificationToken"] = token
            }));
        if ((int)reponse.StatusCode != 302)
            throw new InvalidOperationException(
                $"La connexion de test de {userName} a échoué : {(int)reponse.StatusCode}.");
        return client;
    }

    public static async Task<string> RecupererJetonAntifalsificationAsync(HttpClient client, string url)
    {
        var html = await client.GetStringAsync(url);
        var correspondance = Regex.Match(
            html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        if (!correspondance.Success)
            throw new InvalidOperationException($"Jeton antifalsification introuvable sur {url}.");
        return correspondance.Groups[1].Value;
    }

    public async Task AssurerUtilisateursAsync()
    {
        if (_utilisateursCrees) return;
        _utilisateursCrees = true;

        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await CreerUtilisateurAsync(userManager, AdminUserName, AppRoles.Admin);
        await CreerUtilisateurAsync(userManager, EmployeUserName, AppRoles.Employe);
    }

    private static async Task CreerUtilisateurAsync(
        UserManager<ApplicationUser> userManager, string userName, string role)
    {
        if (await userManager.FindByNameAsync(userName) is not null) return;
        var utilisateur = new ApplicationUser
        {
            UserName = userName,
            Email = $"{userName}@test.local",
            DisplayName = $"Compte de test {role}",
            EmailConfirmed = true
        };
        var creation = await userManager.CreateAsync(utilisateur, MotDePasseTest);
        if (!creation.Succeeded)
            throw new InvalidOperationException(
                "Création du compte de test impossible : " +
                string.Join("; ", creation.Errors.Select(erreur => erreur.Description)));
        var ajoutRole = await userManager.AddToRoleAsync(utilisateur, role);
        if (!ajoutRole.Succeeded)
            throw new InvalidOperationException(
                "Ajout du rôle de test impossible : " +
                string.Join("; ", ajoutRole.Errors.Select(erreur => erreur.Description)));
    }

    public ApplicationDbContext CreerContexte()
    {
        var scope = Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        foreach (var suffixe in new[] { "", "-shm", "-wal", "-journal" })
        {
            var chemin = _dbPath + suffixe;
            if (File.Exists(chemin)) File.Delete(chemin);
        }
    }
}
