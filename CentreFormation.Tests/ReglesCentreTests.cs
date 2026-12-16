using CentreFormation.Models;
using CentreFormation.Services;

namespace CentreFormation.Tests;

public class ReglesCentreTests
{
    private static Formation NouvelleFormation(Salle salle, Formateur formateur, DateTime debut, DateTime fin) => new()
    {
        Intitule = "Nouvelle formation",
        DateDebut = debut,
        DateFin = fin,
        Prix = 1000m,
        NombreHeures = 20,
        SalleId = salle.Id,
        FormateurId = formateur.Id
    };

    [Fact]
    public async Task Formation_DatesQuiSeChevauchentDansLaMemeSalle_EstRefusee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle();
        var formateur = db.AjouterFormateur();
        db.AjouterFormation(salle, formateur, new DateTime(2027, 1, 10), new DateTime(2027, 1, 20));

        var candidate = NouvelleFormation(salle, formateur, new DateTime(2027, 1, 15), new DateTime(2027, 1, 25));
        var erreurs = await ReglesCentre.ValiderFormationAsync(db.Context, candidate, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains(erreurs, erreur => erreur.Message.Contains("déjà occupée"));
    }

    [Fact]
    public async Task Formation_DatesSansChevauchement_EstAcceptee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle();
        var formateur = db.AjouterFormateur();
        db.AjouterFormation(salle, formateur, new DateTime(2027, 1, 10), new DateTime(2027, 1, 20));

        var candidate = NouvelleFormation(salle, formateur, new DateTime(2027, 1, 21), new DateTime(2027, 1, 31));
        var erreurs = await ReglesCentre.ValiderFormationAsync(db.Context, candidate, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(erreurs);
    }

    [Fact]
    public async Task Formation_SalleIndisponible_EstRefusee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle(disponibilite: false);
        var formateur = db.AjouterFormateur();

        var candidate = NouvelleFormation(salle, formateur, new DateTime(2027, 2, 1), new DateTime(2027, 2, 10));
        var erreurs = await ReglesCentre.ValiderFormationAsync(db.Context, candidate, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains(erreurs, erreur => erreur.Message.Contains("indisponible"));
    }

    [Fact]
    public async Task Formation_ModificationEnGardantSaSalleDevenueIndisponible_EstAcceptee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle();
        var formateur = db.AjouterFormateur();
        var formation = db.AjouterFormation(salle, formateur, new DateTime(2027, 3, 1), new DateTime(2027, 3, 10));

        // La salle devient indisponible après la création de la formation.
        salle.Disponibilite = false;
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var modifiee = NouvelleFormation(salle, formateur, formation.DateDebut, formation.DateFin);
        modifiee.Id = formation.Id;
        var erreurs = await ReglesCentre.ValiderFormationAsync(db.Context, modifiee, formation.Id, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(erreurs);
    }

    [Fact]
    public async Task Inscription_ConfirmeeAuDelaDeLaCapacite_EstRefusee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle(capacite: 1);
        var formateur = db.AjouterFormateur();
        var formation = db.AjouterFormation(salle, formateur, new DateTime(2027, 4, 1), new DateTime(2027, 4, 10));
        var premier = db.AjouterStagiaire("CNE001", "premier@test.local");
        var second = db.AjouterStagiaire("CNE002", "second@test.local");
        db.AjouterInscription(premier, formation, StatutsInscription.Confirmee);

        var erreurs = await ReglesCentre.ValiderInscriptionAsync(
            db.Context, second.Id, formation.Id, StatutsInscription.Confirmee, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains(erreurs, erreur => erreur.Message.Contains("complète"));
    }

    [Fact]
    public async Task Inscription_EnAttenteQuandLaSalleEstPleine_EstAcceptee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle(capacite: 1);
        var formateur = db.AjouterFormateur();
        var formation = db.AjouterFormation(salle, formateur, new DateTime(2027, 4, 1), new DateTime(2027, 4, 10));
        var premier = db.AjouterStagiaire("CNE001", "premier@test.local");
        var second = db.AjouterStagiaire("CNE002", "second@test.local");
        db.AjouterInscription(premier, formation, StatutsInscription.Confirmee);

        var erreurs = await ReglesCentre.ValiderInscriptionAsync(
            db.Context, second.Id, formation.Id, StatutsInscription.EnAttente, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(erreurs);
    }
}
