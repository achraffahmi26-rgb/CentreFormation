using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Stagiaires;

public class DeleteModel(ApplicationDbContext context, ILogger<DeleteModel> logger) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Stagiaire Stagiaire { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var stagiaire = await context.Stagiaires.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (stagiaire is null) return NotFound();
        Id = id;
        Stagiaire = stagiaire;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var stagiaire = await context.Stagiaires.FirstOrDefaultAsync(item => item.Id == Id);
        if (stagiaire is null) return NotFound();
        context.Stagiaires.Remove(stagiaire);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "Le stagiaire a été supprimé.";
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Impossible de supprimer le stagiaire {StagiaireId}.", Id);
            TempData["Erreur"] = "Ce stagiaire possède des inscriptions et ne peut pas être supprimé.";
        }
        return RedirectToPage("Index");
    }
}
