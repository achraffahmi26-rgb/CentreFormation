using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Employes;

public class DeleteModel(ApplicationDbContext context, ILogger<DeleteModel> logger) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Employe Employe { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var employe = await FindEmployeAsync(id, tracked: false);
        if (employe is null)
        {
            return NotFound();
        }

        Id = id;
        Employe = employe;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var employe = await FindEmployeAsync(Id, tracked: true);
        if (employe is null)
        {
            return NotFound();
        }

        context.Employes.Remove(employe);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "L'employé a été supprimé.";
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Impossible de supprimer l'employé {EmployeId}.", Id);
            TempData["Erreur"] = "Cet employé n'a pas pu être supprimé en raison de données liées.";
        }

        return RedirectToPage("Index");
    }

    private Task<Employe?> FindEmployeAsync(int id, bool tracked)
    {
        var query = context.Employes
            .Where(employe => EF.Property<string>(employe, "TypePersonne") == "Employe");
        if (!tracked)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(employe => employe.Id == id);
    }
}
