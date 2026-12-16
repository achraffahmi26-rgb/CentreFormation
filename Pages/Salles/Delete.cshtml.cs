using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Salles;

public class DeleteModel(ApplicationDbContext context, ILogger<DeleteModel> logger) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Salle Salle { get; private set; } = null!;

    public int NombreFormations { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var salle = await context.Salles.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (salle is null) return NotFound();
        Id = id;
        Salle = salle;
        NombreFormations = await context.Formations.CountAsync(formation => formation.SalleId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await context.Formations.AnyAsync(formation => formation.SalleId == Id))
        {
            TempData["Erreur"] = "Cette salle est associée à des formations et ne peut pas être supprimée.";
            return RedirectToPage("Index");
        }
        var salle = await context.Salles.FirstOrDefaultAsync(item => item.Id == Id);
        if (salle is null) return NotFound();
        context.Salles.Remove(salle);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "La salle a été supprimée.";
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la suppression de la salle {SalleId}.", Id);
            TempData["Erreur"] = "La salle ne peut pas être supprimée car elle est encore utilisée.";
        }
        return RedirectToPage("Index");
    }
}
