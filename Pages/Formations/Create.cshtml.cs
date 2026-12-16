using CentreFormation.Data;
using CentreFormation.Models;
using CentreFormation.Services;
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

    public IList<SelectListItem> Formateurs { get; private set; } = [];

    public async Task OnGetAsync() => await ChargerListesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        foreach (var (cle, message) in await ReglesCentre.ValiderFormationAsync(context, Formation))
            ModelState.AddModelError(cle, message);
        if (!ModelState.IsValid)
        {
            await ChargerListesAsync();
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
            await ChargerListesAsync();
            return Page();
        }
    }

    private async Task ChargerListesAsync()
    {
        Salles = await context.Salles.AsNoTracking()
            .Where(salle => salle.Disponibilite)
            .OrderBy(salle => salle.Nom)
            .Select(salle => new SelectListItem($"{salle.Nom} · {salle.Capacite} places", salle.Id.ToString()))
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
