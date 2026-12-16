using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formateurs;

public class EditModel(ApplicationDbContext context, ILogger<EditModel> logger) : PageModel
{
    [BindProperty]
    public Formateur Formateur { get; set; } = new();

    [BindProperty]
    public int Id { get; set; }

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
        if (Id != Formateur.Id) return BadRequest();
        if (await context.Personnes.AnyAsync(item => item.Email == Formateur.Email && item.Id != Id))
            ModelState.AddModelError("Formateur.Email", "Cette adresse email est déjà utilisée.");
        if (!ModelState.IsValid) return Page();

        var existant = await context.Formateurs.FirstOrDefaultAsync(item => item.Id == Id);
        if (existant is null) return NotFound();
        existant.Nom = Formateur.Nom;
        existant.Prenom = Formateur.Prenom;
        existant.Specialite = Formateur.Specialite;
        existant.Email = Formateur.Email;
        existant.Telephone = Formateur.Telephone;
        existant.DateNaissance = Formateur.DateNaissance;
        existant.DateEmbauche = Formateur.DateEmbauche;
        existant.SalaireBase = Formateur.SalaireBase;
        existant.NombreHeures = Formateur.NombreHeures;

        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "Les informations du formateur ont été modifiées.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la modification du formateur {FormateurId}.", Id);
            ModelState.AddModelError(string.Empty, "La modification a échoué. Vérifiez les informations puis réessayez.");
            return Page();
        }
    }
}
