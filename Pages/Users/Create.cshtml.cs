using System.ComponentModel.DataAnnotations;
using CentreFormation.Data;
using CentreFormation.Models;
using CentreFormation.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Users;

public class CreateModel(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var user = new ApplicationUser
            {
                DisplayName = Input.NomComplet.Trim(),
                UserName = Input.Identifiant.Trim(),
                Email = Input.Email.Trim()
            };

            var createResult = await userManager.CreateAsync(user, Input.MotDePasse);
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(createResult);
                return Page();
            }

            var roleResult = await userManager.AddToRoleAsync(user, AppRoles.Employe);
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(roleResult);
                return Page();
            }

            await transaction.CommitAsync();
            TempData["Succes"] = "Le compte Employé a été créé.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            await transaction.RollbackAsync();
            logger.LogError(exception, "Échec de la création d'un compte utilisateur.");
            ModelState.AddModelError(string.Empty, "Le compte n'a pas pu être enregistré. Vérifiez les informations puis réessayez.");
            return Page();
        }
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }

    public sealed class InputModel
    {
        [Required(ErrorMessage = "Le nom complet est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom complet ne peut pas dépasser 100 caractères")]
        [Display(Name = "Nom complet")]
        public string NomComplet { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'identifiant est obligatoire")]
        [StringLength(64, ErrorMessage = "L'identifiant ne peut pas dépasser 64 caractères")]
        [Display(Name = "Identifiant")]
        public string Identifiant { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire")]
        [EmailAddress(ErrorMessage = "Adresse e-mail invalide")]
        [StringLength(254)]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 12, ErrorMessage = "Le mot de passe doit contenir au moins 12 caractères")]
        [Display(Name = "Mot de passe temporaire")]
        public string MotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmation du mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas")]
        [Display(Name = "Confirmer le mot de passe")]
        public string ConfirmationMotDePasse { get; set; } = string.Empty;
    }
}
