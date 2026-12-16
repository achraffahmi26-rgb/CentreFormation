using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CentreFormation.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Le nom complet est obligatoire")]
    [StringLength(100, ErrorMessage = "Le nom complet ne peut pas dépasser 100 caractères")]
    [Display(Name = "Nom complet")]
    public string DisplayName { get; set; } = string.Empty;
}
