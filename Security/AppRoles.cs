namespace CentreFormation.Security;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Employe = "Employe";

    public static readonly string[] All = [Admin, Employe];
}

public static class AppPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string AdminOrEmploye = "AdminOrEmploye";
}
