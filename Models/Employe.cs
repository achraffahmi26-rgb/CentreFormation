using System.ComponentModel.DataAnnotations;

namespace CentreFormation.Models;

public class Employe : Personne
{
    [Display(Name = "Date d'embauche")]
    public DateTime DateEmbauche { get; set; }

    [Display(Name = "Salaire de base")]
    [Range(typeof(decimal), "0", "100000000", ErrorMessage = "Le salaire doit être positif ou nul")]
    public decimal SalaireBase { get; set; }

    public virtual decimal CalculTotalSalaire(decimal remHeure)
    {
        return SalaireBase + remHeure;
    }
}
