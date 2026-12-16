using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CentreFormation.Models;

public class Formateur : Employe
{
    [Display(Name = "Spécialité")]
    [Required(ErrorMessage = "La spécialité est obligatoire")]
    [StringLength(100)]
    public string Specialite { get; set; } = string.Empty;

    [Display(Name = "Nombre d'heures")]
    [Range(0, 10000, ErrorMessage = "Le nombre d'heures ne peut pas être négatif")]
    public int NombreHeures { get; set; }

    [BindNever, ValidateNever]
    public ICollection<Formation> Formations { get; set; } = new List<Formation>();

    public override decimal CalculTotalSalaire(decimal remHeure)
    {
        return SalaireBase + (NombreHeures * remHeure);
    }
}
