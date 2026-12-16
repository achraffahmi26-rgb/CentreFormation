using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formations;

public class CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public Formation Formation { get; set; } = new();

    public IList<SelectListItem> Salles { get; private set; } = [];

    public async Task OnGetAsync() => await ChargerSallesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await context.Salles.AnyAsync(salle => salle.Id == Formation.SalleId))
            ModelState.AddModelError("Formation.SalleId", "Sélectionnez une salle existante.");
        if (!ModelState.IsValid)
        {
            await ChargerSallesAsync();
            return Page();
        }

        try
        {
            context.Formations.Add(Formation);
            await context.SaveChangesAsync();
            TempData["Succes"] = "La formation a été ajoutée.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de l'ajout de la formation.");
            ModelState.AddModelError(string.Empty, "L'enregistrement a échoué. Vérifiez les informations puis réessayez.");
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
