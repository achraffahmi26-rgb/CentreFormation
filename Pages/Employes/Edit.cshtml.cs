using System.ComponentModel.DataAnnotations;
using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Employes;

public class EditModel(ApplicationDbContext context, ILogger<EditModel> logger) : PageModel
{
    [BindProperty]
    public EmployeInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var employe = await FindEmployeAsync(id, tracked: false);
        if (employe is null)
        {
            return NotFound();
        }

        Input = new EmployeInput
        {
            Id = employe.Id,
            Nom = employe.Nom,
            Prenom = employe.Prenom,
            Email = employe.Email,
            Telephone = employe.Telephone,
            DateNaissance = employe.DateNaissance,
            DateEmbauche = employe.DateEmbauche,
            SalaireBase = employe.SalaireBase
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateDates(Input);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var employe = await FindEmployeAsync(Input.Id, tracked: true);
        if (employe is null)
        {
            return NotFound();
        }

        employe.Nom = Input.Nom.Trim();
        employe.Prenom = Input.Prenom.Trim();
        employe.Email = Input.Email.Trim();
        employe.Telephone = Input.Telephone?.Trim() ?? string.Empty;
        employe.DateNaissance = Input.DateNaissance;
        employe.DateEmbauche = Input.DateEmbauche;
        employe.SalaireBase = Input.SalaireBase;
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "Les informations de l'employé ont été modifiées.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de la modification de l'employé {EmployeId}.", Input.Id);
            ModelState.AddModelError(string.Empty, "La modification a échoué. Vérifiez que l'adresse e-mail n'est pas déjà utilisée.");
            return Page();
        }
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

    private void ValidateDates(EmployeInput input)
    {
        if (input.DateNaissance.Date > DateTime.Today)
        {
            ModelState.AddModelError("Input.DateNaissance", "La date de naissance ne peut pas être dans le futur.");
        }

        if (input.DateEmbauche.Date > DateTime.Today)
        {
            ModelState.AddModelError("Input.DateEmbauche", "La date d'embauche ne peut pas être dans le futur.");
        }
    }

    public sealed class EmployeInput
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire")]
        [EmailAddress(ErrorMessage = "Adresse e-mail invalide")]
        [StringLength(254)]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [StringLength(30)]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime DateNaissance { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime DateEmbauche { get; set; } = DateTime.Today;

        [Range(typeof(decimal), "0", "100000000", ErrorMessage = "Le salaire doit être positif ou nul")]
        [Display(Name = "Salaire de base (MAD)")]
        public decimal SalaireBase { get; set; }
    }
}
