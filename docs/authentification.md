# Authentification et autorisations

L'application utilise ASP.NET Core Identity avec les rôles `Admin` et `Employe`. Les comptes de connexion (`ApplicationUser`) restent distincts des personnes et employés métier.

## Appliquer la migration

La migration additive `20261214110000_AddIdentity` crée les tables `AspNet*` et leurs index. Elle ne modifie pas les tables métier. Arrêtez l'application, vérifiez la migration, puis appliquez-la depuis le dossier du projet après autorisation :

```powershell
dotnet ef database update
```

Cette commande cible la base définie par `ConnectionStrings:DefaultConnection` dans `appsettings.json`. Ne l'exécutez pas sur la base de production avant d'avoir sauvegardé celle-ci et obtenu l'approbation requise.

Alignez également l'outil EF global sur la version des packages du projet pour éviter les avertissements de compatibilité :

```powershell
dotnet tool update --global dotnet-ef --version 10.0.16
```

## Créer le premier compte Admin

Après l'application de la migration, ouvrez PowerShell dans le dossier du projet. Les variables sont lues uniquement par le processus de provisionnement et supprimées ensuite. Le mot de passe est saisi sans être affiché et n'est jamais inscrit dans le code :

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
