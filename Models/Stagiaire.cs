using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CentreFormation.Models;

public class Stagiaire : Personne
{
    [Display(Name = "CNE")]
    [Required(ErrorMessage = "Le CNE est obligatoire")]
    [StringLength(20)]
    public string CNE { get; set; } = string.Empty;

    [Display(Name = "Niveau d'étude")]
    [Required(ErrorMessage = "Le niveau d'étude est obligatoire")]
    [StringLength(50)]
    public string NiveauEtude { get; set; } = string.Empty;

    [Display(Name = "Date d'inscription")]
    public DateTime DateInscription { get; set; } = DateTime.Today;

    [BindNever, ValidateNever]
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
