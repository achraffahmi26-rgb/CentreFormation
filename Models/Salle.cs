using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CentreFormation.Models;

public class Salle
{
    public int Id { get; set; }

    [Display(Name = "Nom de la salle")]
    [Required(ErrorMessage = "Le nom de la salle est obligatoire")]
    [StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Capacité")]
    [Range(1, 10000, ErrorMessage = "La capacité doit être supérieure à zéro")]
    public int Capacite { get; set; }

    [Display(Name = "Équipements")]
    [StringLength(500)]
    public string Equipement { get; set; } = string.Empty;

    [Display(Name = "Disponibilité")]
    public bool Disponibilite { get; set; } = true;

    [BindNever, ValidateNever]
    public ICollection<Formation> Formations { get; set; } = new List<Formation>();

    public bool Equals(Salle? salle)
    {
        return salle is not null
            && Id == salle.Id
            && Nom == salle.Nom
            && Capacite == salle.Capacite
            && Equipement == salle.Equipement
            && Disponibilite == salle.Disponibilite;
    }
}
