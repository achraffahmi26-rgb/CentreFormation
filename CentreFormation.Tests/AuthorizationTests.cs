using System.Net;

namespace CentreFormation.Tests;

public class AuthorizationTests : IClassFixture<CentreFormationFactory>
{
    private readonly CentreFormationFactory _factory;

    public AuthorizationTests(CentreFormationFactory factory) => _factory = factory;

    [Fact]
    public async Task Visiteur_TableauDeBord_RedirigeVersLaConnexion()
    {
        var client = _factory.CreerClient();

        var reponse = await client.GetAsync("/Dashboard/Index", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, reponse.StatusCode);
        Assert.Contains("/Account/Login", reponse.Headers.Location?.ToString() ?? string.Empty);
    }

    [Fact]
    public async Task Employe_PageUtilisateurs_AccesRefuse()
    {
        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.EmployeUserName);

        var reponse = await client.GetAsync("/Users/Index", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, reponse.StatusCode);
        Assert.Contains("/Account/AccessDenied", reponse.Headers.Location?.ToString() ?? string.Empty);
    }

    [Fact]
    public async Task Employe_TableauDeBord_AccesAutorise()
    {
        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.EmployeUserName);

        var reponse = await client.GetAsync("/Dashboard/Index", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
    }

    [Fact]
    public async Task Admin_PageUtilisateurs_AccesAutorise()
    {
        var client = await _factory.CreerClientConnecteAsync(CentreFormationFactory.AdminUserName);

        var reponse = await client.GetAsync("/Users/Index", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
    }
}
