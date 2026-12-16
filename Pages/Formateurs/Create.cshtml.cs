using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formateurs;

public class CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public Formateur Formateur { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await context.Personnes.AnyAsync(personne => personne.Email == Formateur.Email))
            ModelState.AddModelError("Formateur.Email", "Cette adresse email est déjà utilisée.");
        if (!ModelState.IsValid) return Page();

        try
        {
            context.Formateurs.Add(Formateur);
            await context.SaveChangesAsync();
            TempData["Succes"] = "Le formateur a été ajouté.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de l'ajout du formateur.");
            ModelState.AddModelError(string.Empty, "L'enregistrement a échoué. Vérifiez les informations puis réessayez.");
            return Page();
        }
    }
}
