using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Stagiaires;

public class EditModel(ApplicationDbContext context, ILogger<EditModel> logger) : PageModel
{
    [BindProperty]
    public Stagiaire Stagiaire { get; set; } = new();

    [BindProperty]
    public int Id { get; set; }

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
        if (Id != Stagiaire.Id) return BadRequest();
        if (await context.Stagiaires.AnyAsync(item => item.CNE == Stagiaire.CNE && item.Id != Id))
            ModelState.AddModelError("Stagiaire.CNE", "Ce CNE est déjà associé à un stagiaire.");
        if (await context.Personnes.AnyAsync(item => item.Email == Stagiaire.Email && item.Id != Id))
            ModelState.AddModelError("Stagiaire.Email", "Cette adresse email est déjà utilisée.");
        if (!ModelState.IsValid) return Page();

        var existant = await context.Stagiaires.FirstOrDefaultAsync(item => item.Id == Id);
        if (existant is null) return NotFound();
        existant.Nom = Stagiaire.Nom;
        existant.Prenom = Stagiaire.Prenom;
        existant.CNE = Stagiaire.CNE;
        existant.NiveauEtude = Stagiaire.NiveauEtude;
        existant.Email = Stagiaire.Email;
        existant.Telephone = Stagiaire.Telephone;
        existant.DateNaissance = Stagiaire.DateNaissance;
        existant.DateInscription = Stagiaire.DateInscription;

        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "Les informations du stagiaire ont été modifiées.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la modification du stagiaire {StagiaireId}.", Id);
            ModelState.AddModelError(string.Empty, "La modification a échoué. Vérifiez les informations puis réessayez.");
            return Page();
        }
    }
}
