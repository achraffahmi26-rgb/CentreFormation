using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formations;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<Formation> Formations { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<Formation> requete = context.Formations.AsNoTracking().Include(formation => formation.Salle).Include(formation => formation.Formateur);
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(formation => formation.Intitule.Contains(terme) || formation.Salle.Nom.Contains(terme) || (formation.Formateur != null && (formation.Formateur.Nom.Contains(terme) || formation.Formateur.Prenom.Contains(terme))));
        }
        Formations = await requete.OrderByDescending(formation => formation.DateDebut).ToListAsync();
    }
}
