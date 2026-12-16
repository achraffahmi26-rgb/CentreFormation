using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Inscriptions;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Inscription Inscription { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var inscription = await context.Inscriptions.AsNoTracking()
            .Include(item => item.Stagiaire)
            .Include(item => item.Formation)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (inscription is null) return NotFound();
        Inscription = inscription;
        return Page();
    }
}
