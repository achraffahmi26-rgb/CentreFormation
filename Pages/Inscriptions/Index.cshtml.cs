using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Inscriptions;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<Inscription> Inscriptions { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<Inscription> requete = context.Inscriptions.AsNoTracking()
            .Include(inscription => inscription.Stagiaire)
            .Include(inscription => inscription.Formation);
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(inscription =>
                inscription.Stagiaire.Nom.Contains(terme)
                || inscription.Stagiaire.Prenom.Contains(terme)
                || inscription.Formation.Intitule.Contains(terme));
        }
        Inscriptions = await requete.OrderByDescending(inscription => inscription.DateInscription).ToListAsync();
    }
}
