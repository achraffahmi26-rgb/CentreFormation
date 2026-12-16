using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Stagiaires;

public class CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public Stagiaire Stagiaire { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await context.Stagiaires.AnyAsync(stagiaire => stagiaire.CNE == Stagiaire.CNE))
            ModelState.AddModelError("Stagiaire.CNE", "Ce CNE est déjà associé à un stagiaire.");
        if (await context.Personnes.AnyAsync(personne => personne.Email == Stagiaire.Email))
            ModelState.AddModelError("Stagiaire.Email", "Cette adresse email est déjà utilisée.");
        if (!ModelState.IsValid) return Page();

        try
        {
            context.Stagiaires.Add(Stagiaire);
            await context.SaveChangesAsync();
            TempData["Succes"] = "Le stagiaire a été ajouté.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de l'ajout du stagiaire.");
            ModelState.AddModelError(string.Empty, "L'enregistrement a échoué. Vérifiez les informations puis réessayez.");
            return Page();
        }
    }
}
