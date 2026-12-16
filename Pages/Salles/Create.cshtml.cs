using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Salles;

public class CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public Salle Salle { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        try
        {
            context.Salles.Add(Salle);
            await context.SaveChangesAsync();
            TempData["Succes"] = "La salle a été ajoutée.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de l'ajout de la salle.");
            ModelState.AddModelError(string.Empty, "L'enregistrement de la salle a échoué.");
            return Page();
        }
    }
}
