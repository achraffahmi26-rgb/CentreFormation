using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Employes;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Employe Employe { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Employe = await context.Employes
            .AsNoTracking()
            .Where(employe => EF.Property<string>(employe, "TypePersonne") == "Employe")
            .FirstOrDefaultAsync(employe => employe.Id == id) ?? null!;
        return Employe is null ? NotFound() : Page();
    }
}
