using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formations;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Formation Formation { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var formation = await context.Formations.AsNoTracking()
            .Include(item => item.Salle)
            .Include(item => item.Formateur)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (formation is null) return NotFound();
        Formation = formation;
        return Page();
    }
}
