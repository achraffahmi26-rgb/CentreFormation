# Authentification et autorisations

L'application utilise ASP.NET Core Identity avec les rôles `Admin` et `Employe`. Les comptes de connexion (`ApplicationUser`) restent distincts des personnes et employés métier.

## Base de données au premier démarrage

Les migrations Entity Framework sont appliquées automatiquement au démarrage
de l'application : sur une machine neuve, `dotnet run` crée la base SQLite
définie par `ConnectionStrings:DefaultConnection` dans `appsettings.json`,
avec les tables métier et les tables `AspNet*` d'Identity. Aucune commande
manuelle n'est nécessaire.

Pour remplir une base encore vide avec des données de démonstration (salles,
formateurs, stagiaires, formations, inscriptions), définissez la variable
d'environnement `CENTREFORMATION_SEED_DEMO=true` avant le premier lancement.
Aucun compte de connexion n'est créé par cette option.

## Créer le premier compte Admin

Ouvrez PowerShell dans le dossier du projet. Les variables sont lues uniquement par le processus de provisionnement et supprimées ensuite. Le mot de passe est saisi sans être affiché et n'est jamais inscrit dans le code :

```powershell
$env:CENTREFORMATION_ADMIN_USERNAME = Read-Host "Identifiant Admin"
$env:CENTREFORMATION_ADMIN_EMAIL = Read-Host "Adresse e-mail Admin"
$securePassword = Read-Host "Mot de passe fort" -AsSecureString
$passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
try {
    $env:CENTREFORMATION_ADMIN_PASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)
    dotnet run -- --bootstrap-admin
    if ($LASTEXITCODE -ne 0) { throw "La création du compte Admin a échoué." }
}
finally {
    Remove-Item Env:\CENTREFORMATION_ADMIN_USERNAME -ErrorAction SilentlyContinue
    Remove-Item Env:\CENTREFORMATION_ADMIN_EMAIL -ErrorAction SilentlyContinue
    Remove-Item Env:\CENTREFORMATION_ADMIN_PASSWORD -ErrorAction SilentlyContinue
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer)
}
```

Le mot de passe doit respecter la politique Identity : au moins 12 caractères, avec majuscule, minuscule, chiffre, caractère spécial et au moins quatre caractères distincts. La commande refuse de créer un compte si l'identifiant ou l'adresse e-mail existe déjà. Elle attribue uniquement le rôle Admin au compte initial; les comptes créés depuis l'application reçoivent uniquement le rôle Employe.

## Règles d'accès

Les pages sont protégées côté serveur. Les employés peuvent consulter le tableau de bord, les stagiaires, les formations et les salles, ajouter/modifier les stagiaires et gérer les inscriptions hors suppression. Les pages Formateurs, Employés et Utilisateurs, ainsi que les suppressions ou modifications réservées à l'administration, requièrent le rôle Admin.
