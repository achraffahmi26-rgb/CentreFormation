using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Tests;

/// <summary>
/// Base SQLite en mémoire, isolée pour chaque test : la connexion reste
/// ouverte pendant toute la durée du test, sinon la base disparaît.
/// Aucune base réelle n'est touchée.
/// </summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    public ApplicationDbContext Context { get; }

    public TestDb()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;
        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    public Salle AjouterSalle(string nom = "Salle A", int capacite = 2, bool disponibilite = true)
    {
        var salle = new Salle
        {
            Nom = nom,
            Capacite = capacite,
            Equipement = "Vidéoprojecteur",
            Disponibilite = disponibilite
        };
        Context.Salles.Add(salle);
        Context.SaveChanges();
        return salle;
    }

    public Formateur AjouterFormateur(string email = "formateur@test.local")
    {
        var formateur = new Formateur
        {
            Nom = "Benali",
            Prenom = "Youssef",
            Email = email,
            Telephone = "0600000000",
            DateNaissance = new DateTime(1990, 1, 1),
            DateEmbauche = new DateTime(2020, 9, 1),
            SalaireBase = 8000m,
            Specialite = "Développement web",
            NombreHeures = 40
        };
        Context.Formateurs.Add(formateur);
        Context.SaveChanges();
        return formateur;
    }

    public Stagiaire AjouterStagiaire(string cne, string email)
    {
        var stagiaire = new Stagiaire
        {
            Nom = "Test",
            Prenom = "Stagiaire",
            Email = email,
            Telephone = "0600000000",
            DateNaissance = new DateTime(2004, 5, 12),
            CNE = cne,
            NiveauEtude = "Bac+3",
            DateInscription = new DateTime(2026, 12, 1)
        };
        Context.Stagiaires.Add(stagiaire);
        Context.SaveChanges();
        return stagiaire;
    }

    public Formation AjouterFormation(
        Salle salle,
        Formateur formateur,
        DateTime debut,
        DateTime fin,
        string intitule = "Formation test")
    {
        var formation = new Formation
        {
            Intitule = intitule,
            DateDebut = debut,
            DateFin = fin,
            Prix = 1500m,
            NombreHeures = 30,
            SalleId = salle.Id,
            FormateurId = formateur.Id
        };
        Context.Formations.Add(formation);
        Context.SaveChanges();
        return formation;
    }

    public Inscription AjouterInscription(Stagiaire stagiaire, Formation formation, string statut)
    {
        var inscription = new Inscription
        {
            StagiaireId = stagiaire.Id,
            FormationId = formation.Id,
            Statut = statut,
            DateInscription = new DateTime(2026, 12, 10)
        };
        Context.Inscriptions.Add(inscription);
        Context.SaveChanges();
        return inscription;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
