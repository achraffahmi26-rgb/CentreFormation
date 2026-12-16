using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Stagiaires;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<Stagiaire> Stagiaires { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<Stagiaire> requete = context.Stagiaires.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(stagiaire =>
                stagiaire.Nom.Contains(terme)
                || stagiaire.Prenom.Contains(terme)
                || stagiaire.CNE.Contains(terme));
        }

        Stagiaires = await requete.OrderBy(stagiaire => stagiaire.Nom).ThenBy(stagiaire => stagiaire.Prenom).ToListAsync();
    }
}
