using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Salles;

public class EditModel(ApplicationDbContext context, ILogger<EditModel> logger) : PageModel
{
    [BindProperty]
    public Salle Salle { get; set; } = new();

    [BindProperty]
    public int Id { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var salle = await context.Salles.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (salle is null) return NotFound();
        Id = id;
        Salle = salle;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Id != Salle.Id) return BadRequest();
        if (!ModelState.IsValid) return Page();
        var existante = await context.Salles.FirstOrDefaultAsync(item => item.Id == Id);
        if (existante is null) return NotFound();
        existante.Nom = Salle.Nom;
        existante.Capacite = Salle.Capacite;
        existante.Equipement = Salle.Equipement;
        existante.Disponibilite = Salle.Disponibilite;
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "La salle a été modifiée.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la modification de la salle {SalleId}.", Id);
            ModelState.AddModelError(string.Empty, "La modification de la salle a échoué.");
            return Page();
        }
    }
}
