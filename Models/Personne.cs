using System.ComponentModel.DataAnnotations;

namespace CentreFormation.Models;

public class Personne
{
    public int Id { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Prénom")]
    [Required(ErrorMessage = "Le prénom est obligatoire")]
    [StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Display(Name = "Adresse e-mail")]
    [Required(ErrorMessage = "L'adresse email est obligatoire")]
    [EmailAddress(ErrorMessage = "Adresse email invalide")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Téléphone")]
    [Phone(ErrorMessage = "Numéro de téléphone invalide")]
    [StringLength(30)]
    public string Telephone { get; set; } = string.Empty;

    [Display(Name = "Date de naissance")]
    public DateTime DateNaissance { get; set; }

    public int CalculerAge(DateTime dateCourante)
    {
        int age = dateCourante.Year - DateNaissance.Year;

        if (DateNaissance.Date > dateCourante.AddYears(-age).Date)
        {
            age--;
        }

        return age;
    }

    public override string ToString()
    {
        return $"{Prenom} {Nom}";
    }
}
