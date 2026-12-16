using System.Net;
using CentreFormation.Models;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Tests;

/// <summary>
/// Contrôles côté serveur : accès direct aux URLs et aux gestionnaires POST
/// (avec jeton antifalsification), et effet réel en base des refus métier.
/// </summary>
public class SecuriteEtCapaciteTests : IClassFixture<CentreFormationFactory>
{
    private readonly CentreFormationFactory _factory;

    public SecuriteEtCapaciteTests(CentreFormationFactory factory) => _factory = factory;

    private Stagiaire SemerStagiaire(string suffixe)
    {
        using var contexte = _factory.CreerContexte();
        var stagiaire = new Stagiaire
        {
            Nom = $"Secu{suffixe}",
            Prenom = "Test",
            Email = $"secu-{suffixe}@test.local",
            Telephone = "0600000000",
            DateNaissance = new DateTime(2004, 5, 12),
            CNE = $"CNE{suffixe}",
            NiveauEtude = "Bac+3",
            DateInscription = new DateTime(2026, 12, 1)
        };
        contexte.Stagiaires.Add(stagiaire);
        contexte.SaveChanges();
        return stagiaire;
    }

    [Fact]
    public async Task Employe_PostSuppressionStagiaire_RefuseEtEnregistrementConserve()
    {
        var suffixe = Guid.NewGuid().ToString("N")[..8];
        var stagiaire = SemerStagiaire(suffixe);
        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.EmployeUserName);

        // Jeton valide de la session employé, puis POST direct sur le gestionnaire Admin.
        var token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Dashboard/Index");
        var reponse = await client.PostAsync($"/Stagiaires/Delete/{stagiaire.Id}",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Id"] = stagiaire.Id.ToString(),
                ["__RequestVerificationToken"] = token
            }), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, reponse.StatusCode);
        Assert.Contains("/Account/AccessDenied", reponse.Headers.Location?.ToString() ?? string.Empty);
        using var contexte = _factory.CreerContexte();
        Assert.True(await contexte.Stagiaires.AnyAsync(item => item.Id == stagiaire.Id, TestContext.Current.CancellationToken),
            "Le stagiaire ne doit pas avoir été supprimé par un employé.");
    }

    [Fact]
    public async Task Visiteur_PostCreationStagiaire_RedirigeVersConnexionEtRienCree()
    {
        var suffixe = Guid.NewGuid().ToString("N")[..8];
        var cne = $"CNE{suffixe}";
        var client = _factory.CreerClient();
        var token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Account/Login");

        var reponse = await client.PostAsync("/Stagiaires/Create",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Stagiaire.Nom"] = "Visiteur",
                ["Stagiaire.Prenom"] = "Test",
                ["Stagiaire.Email"] = $"visiteur-{suffixe}@test.local",
                ["Stagiaire.Telephone"] = "0600000000",
                ["Stagiaire.DateNaissance"] = "2004-05-12",
                ["Stagiaire.CNE"] = cne,
                ["Stagiaire.NiveauEtude"] = "Bac+3",
                ["Stagiaire.DateInscription"] = "2026-12-01",
                ["__RequestVerificationToken"] = token
            }), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, reponse.StatusCode);
        Assert.Contains("/Account/Login", reponse.Headers.Location?.ToString() ?? string.Empty);
        using var contexte = _factory.CreerContexte();
        Assert.False(await contexte.Stagiaires.AnyAsync(item => item.CNE == cne, TestContext.Current.CancellationToken),
            "Aucun stagiaire ne doit être créé par un visiteur.");
    }

    [Fact]
    public async Task Inscription_ConfirmeeQuandSallePleine_RefuseeEtAucunEnregistrementCree()
    {
        var suffixe = Guid.NewGuid().ToString("N")[..8];
        int formationId, secondStagiaireId;
        using (var contexte = _factory.CreerContexte())
        {
            var salle = new Salle
            {
                Nom = $"Salle pleine {suffixe}", Capacite = 1,
                Equipement = "Vidéoprojecteur", Disponibilite = true
            };
            var formateur = new Formateur
            {
                Nom = "Benali", Prenom = "Youssef",
                Email = $"formateur-{suffixe}@test.local", Telephone = "0600000000",
                DateNaissance = new DateTime(1990, 1, 1), DateEmbauche = new DateTime(2020, 9, 1),
                SalaireBase = 8000m, Specialite = "Web", NombreHeures = 40
            };
            contexte.AddRange(salle, formateur);
            await contexte.SaveChangesAsync(TestContext.Current.CancellationToken);
            var formation = new Formation
            {
                Intitule = $"Formation pleine {suffixe}",
                DateDebut = new DateTime(2027, 7, 1), DateFin = new DateTime(2027, 7, 10),
                Prix = 1000m, NombreHeures = 20, SalleId = salle.Id, FormateurId = formateur.Id
            };
            contexte.Formations.Add(formation);
            await contexte.SaveChangesAsync(TestContext.Current.CancellationToken);
            formationId = formation.Id;

            var premier = SemerStagiaireDans(contexte, $"{suffixe}a");
            var second = SemerStagiaireDans(contexte, $"{suffixe}b");
            secondStagiaireId = second.Id;
            contexte.Inscriptions.Add(new Inscription
            {
                StagiaireId = premier.Id, FormationId = formationId,
                Statut = StatutsInscription.Confirmee, DateInscription = new DateTime(2026, 12, 10)
            });
            await contexte.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.AdminUserName);
        var token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Inscriptions/Create");
        var reponse = await client.PostAsync("/Inscriptions/Create",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Inscription.StagiaireId"] = secondStagiaireId.ToString(),
                ["Inscription.FormationId"] = formationId.ToString(),
                ["Inscription.Statut"] = StatutsInscription.Confirmee,
                ["Inscription.DateInscription"] = "2026-12-10",
                ["__RequestVerificationToken"] = token
            }), TestContext.Current.CancellationToken);

        // Formulaire réaffiché avec le message métier, pas de redirection de succès.
        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        Assert.Contains("complète", System.Net.WebUtility.HtmlDecode(await reponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)));
        using var verification = _factory.CreerContexte();
        Assert.Equal(1, await verification.Inscriptions.CountAsync(
            item => item.FormationId == formationId, TestContext.Current.CancellationToken));
        Assert.False(await verification.Inscriptions.AnyAsync(
            item => item.StagiaireId == secondStagiaireId, TestContext.Current.CancellationToken),
            "L'inscription refusée ne doit pas exister en base.");
    }

    private static Stagiaire SemerStagiaireDans(Data.ApplicationDbContext contexte, string suffixe)
    {
        var stagiaire = new Stagiaire
        {
            Nom = $"Cap{suffixe}", Prenom = "Test",
            Email = $"cap-{suffixe}@test.local", Telephone = "0600000000",
            DateNaissance = new DateTime(2004, 5, 12), CNE = $"CNE{suffixe}",
            NiveauEtude = "Bac+3", DateInscription = new DateTime(2026, 12, 1)
        };
        contexte.Stagiaires.Add(stagiaire);
        contexte.SaveChanges();
        return stagiaire;
    }
}
