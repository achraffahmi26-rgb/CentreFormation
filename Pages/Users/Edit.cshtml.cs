using System.ComponentModel.DataAnnotations;
using CentreFormation.Data;
using CentreFormation.Models;
using CentreFormation.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Pages.Users;

public class EditModel(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<EditModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IList<SelectListItem> Roles { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var userRoles = await userManager.GetRolesAsync(user);
        Input = new InputModel
        {
            Id = user.Id,
            NomComplet = user.DisplayName,
            Identifiant = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Role = userRoles.FirstOrDefault() ?? AppRoles.Employe
        };
        await ChargerRolesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!AppRoles.All.Contains(Input.Role, StringComparer.Ordinal))
        {
            ModelState.AddModelError("Input.Role", "Sélectionnez un rôle valide.");
        }

        if (!ModelState.IsValid)
        {
            await ChargerRolesAsync();
            return Page();
        }

        var user = await userManager.FindByIdAsync(Input.Id);
        if (user is null)
        {
            return NotFound();
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var roleChanges = !currentRoles.Contains(Input.Role, StringComparer.Ordinal);
        if (roleChanges && userManager.GetUserId(User) == user.Id)
        {
            ModelState.AddModelError("Input.Role", "Vous ne pouvez pas modifier le rôle de votre propre compte.");
            await ChargerRolesAsync();
            return Page();
        }

        if (currentRoles.Contains(AppRoles.Admin, StringComparer.Ordinal)
            && Input.Role != AppRoles.Admin
            && (await userManager.GetUsersInRoleAsync(AppRoles.Admin)).Count <= 1)
        {
            ModelState.AddModelError("Input.Role", "Le dernier compte Admin ne peut pas perdre son rôle.");
            await ChargerRolesAsync();
            return Page();
        }

        if (!await roleManager.RoleExistsAsync(Input.Role))
        {
            ModelState.AddModelError("Input.Role", "Le rôle sélectionné n'existe pas.");
            await ChargerRolesAsync();
            return Page();
        }

        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            user.DisplayName = Input.NomComplet.Trim();
            user.UserName = Input.Identifiant.Trim();
            user.Email = Input.Email.Trim();

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(updateResult);
                await ChargerRolesAsync();
                return Page();
            }

            if (roleChanges)
            {
                if (currentRoles.Count > 0)
                {
                    var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        AddIdentityErrors(removeResult);
                        await ChargerRolesAsync();
                        return Page();
                    }
                }

                var addResult = await userManager.AddToRoleAsync(user, Input.Role);
                if (!addResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    AddIdentityErrors(addResult);
                    await ChargerRolesAsync();
                    return Page();
                }
            }

            await transaction.CommitAsync();
            TempData["Succes"] = "Le compte utilisateur a été modifié.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException exception)
        {
            await transaction.RollbackAsync();
            logger.LogError(exception, "Échec de la modification du compte {UserId}.", Input.Id);
            ModelState.AddModelError(string.Empty, "La modification du compte a échoué. Vérifiez les informations puis réessayez.");
            await ChargerRolesAsync();
            return Page();
        }
    }

    private async Task ChargerRolesAsync()
    {
        Roles = await roleManager.Roles
            .Where(role => AppRoles.All.Contains(role.Name!))
            .OrderBy(role => role.Name)
            .Select(role => new SelectListItem(role.Name == AppRoles.Employe ? "Employé" : "Admin", role.Name))
            .ToListAsync();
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
        [Required]
        public string Id { get; set; } = string.Empty;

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

        [Required(ErrorMessage = "Le rôle est obligatoire")]
        [Display(Name = "Rôle")]
        public string Role { get; set; } = AppRoles.Employe;
    }
}
