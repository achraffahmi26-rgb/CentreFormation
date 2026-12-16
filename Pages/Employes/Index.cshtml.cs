using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Employes;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<Employe> Employes { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<Employe> requete = context.Employes
            .AsNoTracking()
            .Where(employe => EF.Property<string>(employe, "TypePersonne") == "Employe");
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(employe =>
                employe.Nom.Contains(terme)
                || employe.Prenom.Contains(terme)
                || employe.Email.Contains(terme));
        }

        Employes = await requete
            .OrderBy(employe => employe.Nom)
            .ThenBy(employe => employe.Prenom)
            .ToListAsync();
    }
}
