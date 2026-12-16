using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formateurs;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Recherche { get; set; }

    public IList<Formateur> Formateurs { get; private set; } = [];

    public async Task OnGetAsync()
    {
        IQueryable<Formateur> requete = context.Formateurs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            requete = requete.Where(formateur =>
                formateur.Nom.Contains(terme)
                || formateur.Prenom.Contains(terme)
                || formateur.Specialite.Contains(terme));
        }
        Formateurs = await requete.OrderBy(formateur => formateur.Nom).ThenBy(formateur => formateur.Prenom).ToListAsync();
    }
}
