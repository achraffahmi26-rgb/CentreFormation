using System.Globalization;
using CentreFormation.Data;
using CentreFormation.ModelBinding;
using CentreFormation.Models;
using CentreFormation.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 12;
        options.Password.RequiredUniqueChars = 4;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddClaimsPrincipalFactory<ApplicationUserClaimsPrincipalFactory>()
    .AddErrorDescriber<FrenchIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".CentreFormation.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppPolicies.AdminOnly, policy => policy.RequireRole(AppRoles.Admin));
    options.AddPolicy(AppPolicies.AdminOrEmploye, policy => policy.RequireRole(AppRoles.Admin, AppRoles.Employe));
});

builder.Services.AddRazorPages(options =>
    {
        options.Conventions.AuthorizeFolder("/");
        options.Conventions.AllowAnonymousToPage("/Index");
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
        options.Conventions.AllowAnonymousToPage("/Error");
        options.Conventions.AllowAnonymousToPage("/Privacy");

        options.Conventions.AuthorizePage("/Dashboard/Index", AppPolicies.AdminOrEmploye);

        options.Conventions.AuthorizeFolder("/Stagiaires", AppPolicies.AdminOrEmploye);
        options.Conventions.AuthorizePage("/Stagiaires/Delete", AppPolicies.AdminOnly);

        options.Conventions.AuthorizeFolder("/Formations", AppPolicies.AdminOrEmploye);
        options.Conventions.AuthorizeFolder("/Formateurs", AppPolicies.AdminOnly);
        options.Conventions.AuthorizeFolder("/Employes", AppPolicies.AdminOnly);
        options.Conventions.AuthorizeFolder("/Users", AppPolicies.AdminOnly);

        options.Conventions.AuthorizePage("/Formations/Create", AppPolicies.AdminOnly);
        options.Conventions.AuthorizePage("/Formations/Edit", AppPolicies.AdminOnly);
        options.Conventions.AuthorizePage("/Formations/Delete", AppPolicies.AdminOnly);

        options.Conventions.AuthorizeFolder("/Salles", AppPolicies.AdminOrEmploye);
        options.Conventions.AuthorizePage("/Salles/Create", AppPolicies.AdminOnly);
        options.Conventions.AuthorizePage("/Salles/Edit", AppPolicies.AdminOnly);
        options.Conventions.AuthorizePage("/Salles/Delete", AppPolicies.AdminOnly);

        options.Conventions.AuthorizeFolder("/Inscriptions", AppPolicies.AdminOrEmploye);
        options.Conventions.AuthorizePage("/Inscriptions/Delete", AppPolicies.AdminOnly);
    })
    .AddMvcOptions(options =>
        options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider()));

var culture = CultureInfo.GetCultureInfo("fr-FR");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culture);
    options.SupportedCultures = [culture];
    options.SupportedUICultures = [culture];
});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est introuvable.")));
builder.Services.AddHostedService<IdentityRoleSeeder>();

var app = builder.Build();

// Premier démarrage : appliquer les migrations pour que la base soit prête
// sans étape manuelle, puis, si demandé, insérer les données de démonstration.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();

    var seedDemo = builder.Configuration.GetValue<bool>("SeedDemoData")
        || string.Equals(
            Environment.GetEnvironmentVariable("CENTREFORMATION_SEED_DEMO"),
            "true",
            StringComparison.OrdinalIgnoreCase);
    if (seedDemo)
        await DemoDataSeeder.SeedIfEmptyAsync(dbContext);
}

if (args.Contains("--bootstrap-admin", StringComparer.OrdinalIgnoreCase))
{
    await FirstAdminBootstrapper.CreateFromEnvironmentAsync(app.Services);
    return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// En développement local (HTTP simple, démo, tests), la redirection
// HTTPS casse l'accès ; elle reste active hors développement.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRequestLocalization();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Visible pour les tests d'intégration (WebApplicationFactory<Program>).
public partial class Program { }
