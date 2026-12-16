using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formateurs;

public class DeleteModel(ApplicationDbContext context, ILogger<DeleteModel> logger) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Formateur Formateur { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var formateur = await context.Formateurs.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (formateur is null) return NotFound();
        Id = id;
        Formateur = formateur;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var formateur = await context.Formateurs.FirstOrDefaultAsync(item => item.Id == Id);
        if (formateur is null) return NotFound();
        if (await context.Formations.AnyAsync(formation => formation.FormateurId == Id))
        {
            TempData["Erreur"] = "Ce formateur est associé à des formations et ne peut pas être supprimé.";
            return RedirectToPage("Index");
        }
        context.Formateurs.Remove(formateur);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "Le formateur a été supprimé.";
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la suppression du formateur {FormateurId}.", Id);
            TempData["Erreur"] = "La suppression du formateur a échoué.";
        }
        return RedirectToPage("Index");
    }
}
