using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Inscriptions;

public class EditModel(ApplicationDbContext context, ILogger<EditModel> logger) : PageModel
{
    private static readonly string[] StatutsDisponibles = ["En attente", "Confirmée", "Annulée"];

    [BindProperty]
    public int Id { get; set; }

    [BindProperty]
    public string Statut { get; set; } = string.Empty;

    public string NomStagiaire { get; private set; } = string.Empty;

    public string IntituleFormation { get; private set; } = string.Empty;

    public IList<SelectListItem> Statuts { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var inscription = await context.Inscriptions.AsNoTracking()
            .Include(item => item.Stagiaire)
            .Include(item => item.Formation)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (inscription is null) return NotFound();
        Id = inscription.Id;
        Statut = inscription.Statut;
        NomStagiaire = $"{inscription.Stagiaire.Prenom} {inscription.Stagiaire.Nom}";
        IntituleFormation = inscription.Formation.Intitule;
        ChargerStatuts();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!StatutsDisponibles.Contains(Statut, StringComparer.Ordinal))
            ModelState.AddModelError(nameof(Statut), "Sélectionnez un statut valide.");
        if (!ModelState.IsValid)
        {
            await ChargerContexteAsync();
            ChargerStatuts();
            return Page();
        }
        var inscription = await context.Inscriptions.FirstOrDefaultAsync(item => item.Id == Id);
        if (inscription is null) return NotFound();
        inscription.Statut = Statut;
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "Le statut de l'inscription a été modifié.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la modification du statut de l'inscription {InscriptionId}.", Id);
            ModelState.AddModelError(string.Empty, "La modification du statut a échoué.");
            await ChargerContexteAsync();
            ChargerStatuts();
            return Page();
        }
    }

    private async Task ChargerContexteAsync()
    {
        var inscription = await context.Inscriptions.AsNoTracking()
            .Include(item => item.Stagiaire)
            .Include(item => item.Formation)
            .FirstOrDefaultAsync(item => item.Id == Id);
        if (inscription is not null)
        {
            NomStagiaire = $"{inscription.Stagiaire.Prenom} {inscription.Stagiaire.Nom}";
            IntituleFormation = inscription.Formation.Intitule;
        }
    }

    private void ChargerStatuts()
    {
        Statuts = StatutsDisponibles.Select(statut => new SelectListItem(statut, statut)).ToList();
    }
}
