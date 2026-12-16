using CentreFormation.Data;
using CentreFormation.Models;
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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var formation = await context.Formations.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (formation is null) return NotFound();
        Id = id;
        Formation = formation;
        await ChargerSallesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Id != Formation.Id) return BadRequest();
        if (!await context.Salles.AnyAsync(salle => salle.Id == Formation.SalleId))
            ModelState.AddModelError("Formation.SalleId", "Sélectionnez une salle existante.");
        if (!ModelState.IsValid)
        {
            await ChargerSallesAsync();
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
            await ChargerSallesAsync();
            return Page();
        }
    }

    private async Task ChargerSallesAsync()
    {
        Salles = await context.Salles.AsNoTracking()
            .OrderBy(salle => salle.Nom)
            .Select(salle => new SelectListItem($"{salle.Nom} · {salle.Capacite} places", salle.Id.ToString()))
            .ToListAsync();
        ViewData["Salles"] = Salles;
    }
}
