using CentreFormation.Data;
using CentreFormation.Models;
using CentreFormation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Inscriptions;

public class CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public Inscription Inscription { get; set; } = new();

    public IList<SelectListItem> Stagiaires { get; private set; } = [];

    public IList<SelectListItem> Formations { get; private set; } = [];

    public IList<SelectListItem> Statuts { get; private set; } = [];

    public async Task OnGetAsync() => await ChargerListesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await context.Stagiaires.AnyAsync(stagiaire => stagiaire.Id == Inscription.StagiaireId))
            ModelState.AddModelError("Inscription.StagiaireId", "Sélectionnez un stagiaire existant.");
        if (!await context.Formations.AnyAsync(formation => formation.Id == Inscription.FormationId))
            ModelState.AddModelError("Inscription.FormationId", "Sélectionnez une formation existante.");
        if (ModelState.IsValid)
        {
            foreach (var (cle, message) in await ReglesCentre.ValiderInscriptionAsync(
                         context, Inscription.StagiaireId, Inscription.FormationId, Inscription.Statut))
                ModelState.AddModelError(cle, message);
        }

        if (!ModelState.IsValid)
        {
            await ChargerListesAsync();
            return Page();
        }

        try
        {
            context.Inscriptions.Add(Inscription);
            await context.SaveChangesAsync();
            TempData["Succes"] = "L'inscription a été enregistrée.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de l'ajout d'une inscription.");
            ModelState.AddModelError(string.Empty, "L'inscription n'a pas pu être enregistrée. Elle existe peut-être déjà.");
            await ChargerListesAsync();
            return Page();
        }
    }

    private async Task ChargerListesAsync()
    {
        Stagiaires = await context.Stagiaires.AsNoTracking().OrderBy(stagiaire => stagiaire.Nom)
            .Select(stagiaire => new SelectListItem($"{stagiaire.Prenom} {stagiaire.Nom} · {stagiaire.CNE}", stagiaire.Id.ToString()))
            .ToListAsync();
        Formations = await context.Formations.AsNoTracking().OrderBy(formation => formation.Intitule)
            .Select(formation => new SelectListItem(formation.Intitule, formation.Id.ToString()))
            .ToListAsync();
        Statuts = StatutsInscription.Tous.Select(statut => new SelectListItem(statut, statut)).ToList();
    }
}
