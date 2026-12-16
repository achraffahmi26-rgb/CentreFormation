using Microsoft.AspNetCore.Identity;

namespace CentreFormation.Security;

public sealed class FrenchIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => Error(nameof(DefaultError), "Une erreur est survenue.");

    public override IdentityError ConcurrencyFailure() => Error(nameof(ConcurrencyFailure), "Le compte a été modifié. Réessayez.");

    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "Le mot de passe est incorrect.");

    public override IdentityError InvalidToken() => Error(nameof(InvalidToken), "Le jeton fourni est invalide ou expiré.");

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), "L'identifiant contient des caractères non autorisés.");

    public override IdentityError InvalidEmail(string? email) =>
        Error(nameof(InvalidEmail), "L'adresse e-mail est invalide.");

    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), "Cet identifiant est déjà utilisé.");

    public override IdentityError DuplicateEmail(string email) =>
        Error(nameof(DuplicateEmail), "Cette adresse e-mail est déjà utilisée.");

    public override IdentityError DuplicateRoleName(string role) =>
        Error(nameof(DuplicateRoleName), "Ce rôle existe déjà.");

    public override IdentityError UserAlreadyInRole(string role) =>
        Error(nameof(UserAlreadyInRole), "L'utilisateur possède déjà ce rôle.");

    public override IdentityError UserNotInRole(string role) =>
        Error(nameof(UserNotInRole), "L'utilisateur ne possède pas ce rôle.");

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"Le mot de passe doit contenir au moins {length} caractères.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "Le mot de passe doit contenir un caractère spécial.");

    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "Le mot de passe doit contenir un chiffre.");

    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "Le mot de passe doit contenir une lettre minuscule.");

    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "Le mot de passe doit contenir une lettre majuscule.");

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Error(nameof(PasswordRequiresUniqueChars), $"Le mot de passe doit contenir au moins {uniqueChars} caractères différents.");

    private static IdentityError Error(string code, string description) =>
        new() { Code = code, Description = description };
}
