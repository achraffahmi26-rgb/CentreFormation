using System.Net;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Tests;

public class CrudTests : IClassFixture<CentreFormationFactory>
{
    private readonly CentreFormationFactory _factory;

    public CrudTests(CentreFormationFactory factory) => _factory = factory;

    private static Dictionary<string, string> FormulaireStagiaire(
        string nom, string cne, string email, string token) => new()
    {
        ["Stagiaire.Nom"] = nom,
        ["Stagiaire.Prenom"] = "Test",
        ["Stagiaire.Email"] = email,
        ["Stagiaire.Telephone"] = "0600000000",
        ["Stagiaire.DateNaissance"] = "2004-05-12",
        ["Stagiaire.CNE"] = cne,
        ["Stagiaire.NiveauEtude"] = "Bac+3",
        ["Stagiaire.DateInscription"] = "2026-12-01",
        ["__RequestVerificationToken"] = token
    };

    [Fact]
    public async Task Stagiaire_AjoutRechercheModificationSuppression_Fonctionnent()
    {
        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.AdminUserName);
        var suffixe = Guid.NewGuid().ToString("N")[..8];
        var nom = $"Crud{suffixe}";
        var cne = $"CNE{suffixe}";
        var email = $"crud-{suffixe}@test.local";

        // Ajout
        var token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Stagiaires/Create");
        var ajout = await client.PostAsync("/Stagiaires/Create",
            new FormUrlEncodedContent(FormulaireStagiaire(nom, cne, email, token)), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, ajout.StatusCode);

        int id;
        using (var contexte = _factory.CreerContexte())
        {
            var stagiaire = await contexte.Stagiaires.SingleAsync(item => item.CNE == cne, TestContext.Current.CancellationToken);
            id = stagiaire.Id;
            Assert.Equal(nom, stagiaire.Nom);
        }

        // Recherche
        var recherche = await client.GetStringAsync($"/Stagiaires/Index?Recherche={nom}", TestContext.Current.CancellationToken);
        Assert.Contains(nom, recherche);
        Assert.Contains(cne, recherche);

        // Modification
        token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, $"/Stagiaires/Edit/{id}");
        var formulaire = FormulaireStagiaire($"{nom}Modifie", cne, email, token);
        formulaire["Id"] = id.ToString();
        formulaire["Stagiaire.Id"] = id.ToString();
        var modification = await client.PostAsync($"/Stagiaires/Edit/{id}",
            new FormUrlEncodedContent(formulaire), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, modification.StatusCode);

        using (var contexte = _factory.CreerContexte())
        {
            var stagiaire = await contexte.Stagiaires.SingleAsync(item => item.Id == id, TestContext.Current.CancellationToken);
            Assert.Equal($"{nom}Modifie", stagiaire.Nom);
        }

        // Suppression
        token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, $"/Stagiaires/Delete/{id}");
        var suppression = await client.PostAsync($"/Stagiaires/Delete/{id}",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Id"] = id.ToString(),
                ["__RequestVerificationToken"] = token
            }), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, suppression.StatusCode);

        using (var contexte = _factory.CreerContexte())
        {
            Assert.False(await contexte.Stagiaires.AnyAsync(item => item.Id == id, TestContext.Current.CancellationToken));
        }
    }

    [Fact]
    public async Task Stagiaire_CneOuEmailEnDouble_EstRefuse()
    {
        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.AdminUserName);
        var suffixe = Guid.NewGuid().ToString("N")[..8];
        var cne = $"CNE{suffixe}";
        var email = $"double-{suffixe}@test.local";

        var token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Stagiaires/Create");
        var premier = await client.PostAsync("/Stagiaires/Create",
            new FormUrlEncodedContent(FormulaireStagiaire("Premier", cne, email, token)), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, premier.StatusCode);

        // Même CNE, autre email : refusé, le formulaire est réaffiché.
        token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Stagiaires/Create");
        var doublonCne = await client.PostAsync("/Stagiaires/Create",
            new FormUrlEncodedContent(FormulaireStagiaire(
                "Second", cne, $"autre-{suffixe}@test.local", token)), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, doublonCne.StatusCode);
        Assert.Contains("déjà associé", System.Net.WebUtility.HtmlDecode(await doublonCne.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)));

        // Même email, autre CNE : refusé aussi.
        token = await CentreFormationFactory.RecupererJetonAntifalsificationAsync(
            client, "/Stagiaires/Create");
        var doublonEmail = await client.PostAsync("/Stagiaires/Create",
            new FormUrlEncodedContent(FormulaireStagiaire(
                "Troisieme", $"CNE{suffixe}X", email, token)), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, doublonEmail.StatusCode);
        Assert.Contains("déjà utilisée", System.Net.WebUtility.HtmlDecode(await doublonEmail.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)));

        using var contexte = _factory.CreerContexte();
        Assert.Equal(1, await contexte.Stagiaires.CountAsync(item => item.CNE == cne, TestContext.Current.CancellationToken));
    }
}
