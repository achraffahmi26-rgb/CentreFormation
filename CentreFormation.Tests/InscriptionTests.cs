using CentreFormation.Models;
using CentreFormation.Services;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Tests;

public class InscriptionTests
{
    [Fact]
    public async Task Inscription_ActiveEnDouble_EstRefusee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle(capacite: 10);
        var formateur = db.AjouterFormateur();
        var formation = db.AjouterFormation(salle, formateur, new DateTime(2027, 5, 1), new DateTime(2027, 5, 10));
        var stagiaire = db.AjouterStagiaire("CNE010", "double@test.local");
        db.AjouterInscription(stagiaire, formation, StatutsInscription.EnAttente);

        var erreurs = await ReglesCentre.ValiderInscriptionAsync(
            db.Context, stagiaire.Id, formation.Id, StatutsInscription.Confirmee, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains(erreurs, erreur => erreur.Message.Contains("déjà une inscription active"));
    }

    [Fact]
    public async Task Inscription_ApresAnnulation_LaReinscriptionEstAcceptee()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle(capacite: 10);
        var formateur = db.AjouterFormateur();
        var formation = db.AjouterFormation(salle, formateur, new DateTime(2027, 5, 1), new DateTime(2027, 5, 10));
        var stagiaire = db.AjouterStagiaire("CNE011", "reinscription@test.local");
        var annulee = db.AjouterInscription(stagiaire, formation, StatutsInscription.Confirmee);
        annulee.Statut = StatutsInscription.Annulee;
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var erreurs = await ReglesCentre.ValiderInscriptionAsync(
            db.Context, stagiaire.Id, formation.Id, StatutsInscription.Confirmee, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Empty(erreurs);

        // L'index unique filtré doit aussi laisser passer la réinscription en base.
        db.AjouterInscription(stagiaire, formation, StatutsInscription.Confirmee);
        Assert.Equal(2, await db.Context.Inscriptions.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Suppression_StagiaireAvecInscription_EstBloqueeParLaBase()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle();
        var formateur = db.AjouterFormateur();
        var formation = db.AjouterFormation(salle, formateur, new DateTime(2027, 6, 1), new DateTime(2027, 6, 10));
        var stagiaire = db.AjouterStagiaire("CNE012", "lie@test.local");
        db.AjouterInscription(stagiaire, formation, StatutsInscription.EnAttente);

        // Comme la page de suppression : entité rechargée seule, sans ses inscriptions.
        db.Context.ChangeTracker.Clear();
        var aSupprimer = await db.Context.Stagiaires.SingleAsync(
            item => item.Id == stagiaire.Id, TestContext.Current.CancellationToken);
        db.Context.Stagiaires.Remove(aSupprimer);

        await Assert.ThrowsAsync<DbUpdateException>(() => db.Context.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Suppression_SalleAvecFormation_EstBloqueeParLaBase()
    {
        using var db = new TestDb();
        var salle = db.AjouterSalle();
        var formateur = db.AjouterFormateur();
        db.AjouterFormation(salle, formateur, new DateTime(2027, 6, 1), new DateTime(2027, 6, 10));

        db.Context.ChangeTracker.Clear();
        var aSupprimer = await db.Context.Salles.SingleAsync(
            item => item.Id == salle.Id, TestContext.Current.CancellationToken);
        db.Context.Salles.Remove(aSupprimer);

        await Assert.ThrowsAsync<DbUpdateException>(() => db.Context.SaveChangesAsync(TestContext.Current.CancellationToken));
    }
}
