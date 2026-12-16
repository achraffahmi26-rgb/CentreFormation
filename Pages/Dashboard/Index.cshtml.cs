using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Dashboard;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public int NombreStagiaires { get; private set; }

    public int NombreFormateurs { get; private set; }

    public int NombreEmployes { get; private set; }

    public int NombreFormations { get; private set; }

    public int NombreSalles { get; private set; }

    public int NombreInscriptions { get; private set; }

    public List<Formation> FormationsRecentes { get; private set; } = [];

    public List<Inscription> InscriptionsRecentes { get; private set; } = [];

    public async Task OnGetAsync()
    {
        NombreStagiaires = await context.Stagiaires.CountAsync();
        NombreFormateurs = await context.Formateurs.CountAsync();
        NombreEmployes = await context.Employes.CountAsync(
            employe => EF.Property<string>(employe, "TypePersonne") == "Employe");
        NombreFormations = await context.Formations.CountAsync();
        NombreSalles = await context.Salles.CountAsync();
        NombreInscriptions = await context.Inscriptions.CountAsync();

        FormationsRecentes = await context.Formations
            .AsNoTracking()
            .Include(formation => formation.Salle)
            .Include(formation => formation.Formateur)
            .OrderByDescending(formation => formation.DateDebut)
            .Take(5)
            .ToListAsync();

        InscriptionsRecentes = await context.Inscriptions
            .AsNoTracking()
            .Include(inscription => inscription.Stagiaire)
            .Include(inscription => inscription.Formation)
            .OrderByDescending(inscription => inscription.DateInscription)
            .Take(6)
            .ToListAsync();
    }
}
