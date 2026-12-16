using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Salles;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Salle Salle { get; private set; } = null!;

    public int NombreFormations { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var salle = await context.Salles.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (salle is null) return NotFound();
        Salle = salle;
        NombreFormations = await context.Formations.CountAsync(formation => formation.SalleId == id);
        return Page();
    }
}
