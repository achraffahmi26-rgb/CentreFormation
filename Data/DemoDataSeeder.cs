using CentreFormation.Models;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Data;

/// <summary>
/// Données de démonstration, créées uniquement quand la configuration
/// « SeedDemoData » vaut true (ou la variable d'environnement
/// CENTREFORMATION_SEED_DEMO=true) et que la base est encore vide.
/// Aucun compte de connexion n'est créé ici : le premier Admin reste
/// provisionné par variables d'environnement (voir docs/authentification.md).
/// </summary>
public static class DemoDataSeeder
{
    public static async Task SeedIfEmptyAsync(
        ApplicationDbContext context,
        CancellationToken cancellationToken = default)
    {
        if (await context.Personnes.AnyAsync(cancellationToken)
            || await context.Salles.AnyAsync(cancellationToken)
            || await context.Formations.AnyAsync(cancellationToken))
        {
            return;
        }

        var salleInformatique = new Salle
        {
            Nom = "Salle Informatique 1",
            Capacite = 20,
            Equipement = "20 postes, vidéoprojecteur, tableau blanc",
            Disponibilite = true
        };
        var sallePolyvalente = new Salle
        {
            Nom = "Salle Polyvalente",
            Capacite = 30,
            Equipement = "Tables modulables, écran interactif",
            Disponibilite = true
        };
        var salleMaintenance = new Salle
        {
            Nom = "Salle Réseaux",
            Capacite = 16,
            Equipement = "Baies de brassage, routeurs et commutateurs de travaux pratiques",
            Disponibilite = false
        };

        var formateurDev = new Formateur
        {
            Nom = "Alaoui",
            Prenom = "Sara",
            Email = "sara.alaoui@centre-formation.example",
            Telephone = "0600000001",
            DateNaissance = new DateTime(1990, 4, 12),
            DateEmbauche = new DateTime(2021, 9, 1),
            SalaireBase = 9000m,
            Specialite = "Développement web",
            NombreHeures = 24
        };
        var formateurReseaux = new Formateur
        {
            Nom = "Benali",
            Prenom = "Youssef",
            Email = "youssef.benali@centre-formation.example",
            Telephone = "0600000002",
            DateNaissance = new DateTime(1987, 11, 3),
            DateEmbauche = new DateTime(2019, 9, 1),
            SalaireBase = 9500m,
            Specialite = "Réseaux et systèmes",
            NombreHeures = 18
        };

        var stagiaires = new[]
        {
            new Stagiaire
            {
                Nom = "Idrissi", Prenom = "Lina",
                Email = "lina.idrissi@centre-formation.example", Telephone = "0600000011",
                DateNaissance = new DateTime(2003, 2, 18),
                CNE = "DEMO0001", NiveauEtude = "Bac+2", DateInscription = DateTime.Today.AddDays(-20)
            },
            new Stagiaire
            {
                Nom = "Mansouri", Prenom = "Omar",
                Email = "omar.mansouri@centre-formation.example", Telephone = "0600000012",
                DateNaissance = new DateTime(2002, 7, 25),
                CNE = "DEMO0002", NiveauEtude = "Bac+3", DateInscription = DateTime.Today.AddDays(-18)
            },
            new Stagiaire
            {
                Nom = "Rami", Prenom = "Nora",
                Email = "nora.rami@centre-formation.example", Telephone = "0600000013",
                DateNaissance = new DateTime(2004, 1, 9),
                CNE = "DEMO0003", NiveauEtude = "Bac", DateInscription = DateTime.Today.AddDays(-12)
            }
        };

        var debut = DateTime.Today.AddDays(7);
        var formationWeb = new Formation
        {
            Intitule = "Développement web avec ASP.NET Core",
            Description = "Création d'applications web avec Razor Pages et Entity Framework Core.",
            DateDebut = debut,
            DateFin = debut.AddDays(20),
            Prix = 3500m,
            NombreHeures = 60,
            Salle = salleInformatique,
            Formateur = formateurDev
        };
        var formationReseaux = new Formation
        {
            Intitule = "Administration des réseaux",
            Description = "Adressage IP, routage et services réseau en travaux pratiques.",
            DateDebut = debut.AddDays(30),
            DateFin = debut.AddDays(48),
            Prix = 3000m,
            NombreHeures = 45,
            Salle = sallePolyvalente,
            Formateur = formateurReseaux
        };

        context.Salles.AddRange(salleInformatique, sallePolyvalente, salleMaintenance);
        context.Formateurs.AddRange(formateurDev, formateurReseaux);
        context.Stagiaires.AddRange(stagiaires);
        context.Formations.AddRange(formationWeb, formationReseaux);
        context.Inscriptions.AddRange(
            new Inscription
            {
                Stagiaire = stagiaires[0],
                Formation = formationWeb,
                DateInscription = DateTime.Today.AddDays(-10),
                Statut = StatutsInscription.Confirmee
            },
            new Inscription
            {
                Stagiaire = stagiaires[1],
                Formation = formationWeb,
                DateInscription = DateTime.Today.AddDays(-9),
                Statut = StatutsInscription.Confirmee
            },
            new Inscription
            {
                Stagiaire = stagiaires[2],
                Formation = formationReseaux,
                DateInscription = DateTime.Today.AddDays(-5),
                Statut = StatutsInscription.EnAttente
            });

        await context.SaveChangesAsync(cancellationToken);
    }
}
