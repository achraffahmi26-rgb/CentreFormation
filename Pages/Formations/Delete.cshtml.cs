using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formations;

public class DeleteModel(ApplicationDbContext context, ILogger<DeleteModel> logger) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Formation Formation { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var formation = await context.Formations.AsNoTracking().Include(item => item.Salle).FirstOrDefaultAsync(item => item.Id == id);
        if (formation is null) return NotFound();
        Id = id;
        Formation = formation;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var formation = await context.Formations.FirstOrDefaultAsync(item => item.Id == Id);
        if (formation is null) return NotFound();
        context.Formations.Remove(formation);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "La formation a été supprimée.";
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Impossible de supprimer la formation {FormationId}.", Id);
            TempData["Erreur"] = "Cette formation possède des inscriptions et ne peut pas être supprimée.";
        }
        return RedirectToPage("Index");
    }
}
