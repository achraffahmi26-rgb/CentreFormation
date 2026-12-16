using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Inscriptions;

public class DeleteModel(ApplicationDbContext context, ILogger<DeleteModel> logger) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Inscription Inscription { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var inscription = await context.Inscriptions.AsNoTracking()
            .Include(item => item.Stagiaire)
            .Include(item => item.Formation)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (inscription is null) return NotFound();
        Id = id;
        Inscription = inscription;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var inscription = await context.Inscriptions.FirstOrDefaultAsync(item => item.Id == Id);
        if (inscription is null) return NotFound();
        context.Inscriptions.Remove(inscription);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "L'inscription a été supprimée.";
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la suppression de l'inscription {InscriptionId}.", Id);
            TempData["Erreur"] = "La suppression de l'inscription a échoué.";
        }
        return RedirectToPage("Index");
    }
}
