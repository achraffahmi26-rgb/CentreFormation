using CentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Users;

public class IndexModel(UserManager<ApplicationUser> userManager) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<UserRow> Utilisateurs { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<ApplicationUser> requete = userManager.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(user =>
                user.DisplayName.Contains(terme)
                || user.UserName!.Contains(terme)
                || user.Email!.Contains(terme));
        }

        var users = await requete.OrderBy(user => user.UserName).ToListAsync();

        var rows = new List<UserRow>(users.Count);
        foreach (var user in users)
        {
            rows.Add(new UserRow(
                user.Id,
                user.DisplayName,
                user.UserName ?? string.Empty,
                user.Email ?? string.Empty,
                await userManager.GetRolesAsync(user)));
        }

        Utilisateurs = rows;
    }

    public sealed record UserRow(
        string Id,
        string NomComplet,
        string Identifiant,
        string Email,
        IList<string> Roles);
}
