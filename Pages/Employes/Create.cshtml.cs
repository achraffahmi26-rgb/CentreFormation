using System.ComponentModel.DataAnnotations;
using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Employes;

public class CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public EmployeInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateDates(Input);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var employe = new Employe
        {
            Nom = Input.Nom.Trim(),
            Prenom = Input.Prenom.Trim(),
            Email = Input.Email.Trim(),
            Telephone = Input.Telephone?.Trim() ?? string.Empty,
            DateNaissance = Input.DateNaissance,
            DateEmbauche = Input.DateEmbauche,
            SalaireBase = Input.SalaireBase
        };
        context.Employes.Add(employe);
        try
        {
            await context.SaveChangesAsync();
            TempData["Succes"] = "L'employé a été ajouté.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Échec de l'ajout d'un employé.");
            ModelState.AddModelError(string.Empty, "L'employé n'a pas pu être enregistré. Vérifiez que son adresse e-mail n'est pas déjà utilisée.");
            return Page();
        }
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
