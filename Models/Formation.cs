using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CentreFormation.Models;

public class Formation : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Intitulé")]
    [Required(ErrorMessage = "L'intitulé de la formation est obligatoire")]
    [StringLength(150)]
    public string Intitule { get; set; } = string.Empty;

    [Display(Name = "Description")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Date de début")]
    public DateTime DateDebut { get; set; }

    [Display(Name = "Date de fin")]
    public DateTime DateFin { get; set; }

    [Display(Name = "Prix")]
    [Range(typeof(decimal), "0", "9999999", ErrorMessage = "Le prix doit être positif ou nul")]
    public decimal Prix { get; set; }

    [Display(Name = "Nombre d'heures")]
    [Range(1, 10000, ErrorMessage = "Le nombre d'heures doit être supérieur à zéro")]
    public int NombreHeures { get; set; }

    [Display(Name = "Salle")]
    public int SalleId { get; set; }

    [BindNever, ValidateNever]
    public Salle Salle { get; set; } = null!;

    // Nullable en base pour les formations créées avant l'ajout du formateur ;
    // le choix d'un formateur est exigé dans les formulaires d'ajout et de modification.
    [Display(Name = "Formateur")]
    public int? FormateurId { get; set; }

    [BindNever, ValidateNever]
    public Formateur? Formateur { get; set; }

    [BindNever, ValidateNever]
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateFin < DateDebut)
        {
            yield return new ValidationResult(
                "La date de fin doit être postérieure ou égale à la date de début.",
                new[] { nameof(DateFin) });
        }
    }
}
