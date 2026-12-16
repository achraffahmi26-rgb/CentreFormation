using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CentreFormation.Models;

public static class StatutsInscription
{
    public const string EnAttente = "En attente";
    public const string Confirmee = "Confirmée";
    public const string Annulee = "Annulée";

    public static readonly string[] Tous = [EnAttente, Confirmee, Annulee];
}

public class Inscription
{
    public int Id { get; set; }

    [Display(Name = "Date d'inscription")]
    public DateTime DateInscription { get; set; } = DateTime.Today;

    [Display(Name = "Statut")]
    [Required(ErrorMessage = "Le statut de l'inscription est obligatoire")]
    [StringLength(30)]
    public string Statut { get; set; } = "En attente";

    [Display(Name = "Stagiaire")]
    public int StagiaireId { get; set; }

    [BindNever, ValidateNever]
    public Stagiaire Stagiaire { get; set; } = null!;

    [Display(Name = "Formation")]
    public int FormationId { get; set; }

    [BindNever, ValidateNever]
    public Formation Formation { get; set; } = null!;
}
