using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Salles;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<Salle> Salles { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<Salle> requete = context.Salles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(salle =>
                salle.Nom.Contains(terme)
                || salle.Equipement.Contains(terme));
        }

        Salles = await requete.OrderBy(salle => salle.Nom).ToListAsync();
    }
}
