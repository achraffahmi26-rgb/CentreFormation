using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Formateurs;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Formateur Formateur { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var formateur = await context.Formateurs.AsNoTracking().Include(item => item.Formations).FirstOrDefaultAsync(item => item.Id == id);
        if (formateur is null) return NotFound();
        Formateur = formateur;
        return Page();
    }
}
