using CentreFormation.Data;
using CentreFormation.Models;
using CentreFormation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formations;

public class EditModel(ApplicationDbContext context, ILogger<EditModel> logger) : PageModel
{
    [BindProperty]
    public Formation Formation { get; set; } = new();

    [BindProperty]
    public int Id { get; set; }

    public IList<SelectListItem> Salles { get; private set; } = [];

    public IList<SelectListItem> Formateurs { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var formation = await context.Formations.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (formation is null) return NotFound();
        Id = id;
        Formation = formation;
        await ChargerListesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Id != Formation.Id) return BadRequest();
        foreach (var (cle, message) in await ReglesCentre.ValiderFormationAsync(context, Formation, Id))
            ModelState.AddModelError(cle, message);
        if (!ModelState.IsValid)
        {
            await ChargerListesAsync();
            return Page();
        }

        var existante = await context.Formations.FirstOrDefaultAsync(item => item.Id == Id);
        if (existante is null) return NotFound();
        existante.Intitule = Formation.Intitule;
        existante.Description = Formation.Description;
        existante.DateDebut = Formation.DateDebut;
        existante.DateFin = Formation.DateFin;
        existante.Prix = Formation.Prix;
        existante.NombreHeures = Formation.NombreHeures;
        existante.SalleId = Formation.SalleId;
        existante.FormateurId = Formation.FormateurId;

        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "La formation a été modifiée.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la modification de la formation {FormationId}.", Id);
            ModelState.AddModelError(string.Empty, "La modification a échoué. Vérifiez les informations puis réessayez.");
            await ChargerListesAsync();
            return Page();
        }
    }

    private async Task ChargerListesAsync()
    {
        // Les salles disponibles, plus la salle actuelle si elle est devenue
        // indisponible, pour ne pas perdre l'affectation existante.
        Salles = await context.Salles.AsNoTracking()
            .Where(salle => salle.Disponibilite || salle.Id == Formation.SalleId)
            .OrderBy(salle => salle.Nom)
            .Select(salle => new SelectListItem(
                salle.Disponibilite
                    ? $"{salle.Nom} · {salle.Capacite} places"
                    : $"{salle.Nom} · {salle.Capacite} places (indisponible)",
                salle.Id.ToString()))
            .ToListAsync();
        Formateurs = await context.Formateurs.AsNoTracking()
            .OrderBy(formateur => formateur.Nom)
            .Select(formateur => new SelectListItem(
                $"{formateur.Prenom} {formateur.Nom} · {formateur.Specialite}", formateur.Id.ToString()))
            .ToListAsync();
        ViewData["Salles"] = Salles;
        ViewData["Formateurs"] = Formateurs;
    }
}
