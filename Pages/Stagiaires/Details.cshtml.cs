using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Stagiaires;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Stagiaire Stagiaire { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var stagiaire = await context.Stagiaires.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (stagiaire is null) return NotFound();
        Stagiaire = stagiaire;
        return Page();
    }
}
