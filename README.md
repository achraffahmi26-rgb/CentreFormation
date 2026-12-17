# Gestion Centre de Formation

Application web de gestion d'un centre de formation : stagiaires, formateurs,
employés, formations, salles et inscriptions, avec connexion sécurisée et
rôles **Admin** / **Employé**. Interface en thème « verre profond » (glassmorphism) : identité prune
dominante (`#2e1547` / `#5b2a86`) et touche ambre (`#f0a832`), barre
latérale prune sombre, cartes translucides floutées sur fond chaud,
bordures fines et ombres profondes.

## Captures d'écran

![Page d'accueil](docs/screenshots/01-accueil.png)
![Connexion](docs/screenshots/02-connexion.png)
![Tableau de bord](docs/screenshots/03-tableau-de-bord.png)
![Formations](docs/screenshots/04-formations.png)
![Inscriptions](docs/screenshots/05-inscriptions.png)
![Stagiaires](docs/screenshots/06-stagiaires.png)
![Nouvelle formation](docs/screenshots/nouvelle-formation.png)
![Tableau de bord — mobile](docs/screenshots/tableau-de-bord-mobile.png)

## Fonctionnalités

- **Stagiaires, formateurs, employés** : dossiers complets, recherche,
  unicité de l'adresse e-mail et du CNE. L'héritage `Personne → Stagiaire /
  Employé → Formateur` et le calcul du salaire illustrent la programmation
  orientée objet (héritage et polymorphisme).
- **Formations** : chaque formation est rattachée à une **salle** et à un
  **formateur**. Une salle indisponible ne peut pas être choisie, deux
  formations ne peuvent pas occuper la même salle sur des périodes qui se
  chevauchent, et une salle trop petite pour les inscriptions déjà
  confirmées est refusée.
- **Inscriptions** : statuts *En attente / Confirmée / Annulée*. Une seule
  inscription active par stagiaire et par formation ; une inscription annulée
  reste dans l'historique sans empêcher une réinscription. Les inscriptions
  confirmées ne dépassent jamais la capacité de la salle.
- **Sécurité** : ASP.NET Core Identity, mots de passe forts, verrouillage
  après échecs répétés, pages protégées côté serveur selon le rôle.
- **Tableau de bord** : indicateurs et dernières activités du centre.

## Technologies

- C# / .NET 10, ASP.NET Core **Razor Pages**
- **Entity Framework Core** + **SQLite** (migrations appliquées
  automatiquement au premier démarrage)
- ASP.NET Core **Identity** (rôles Admin et Employé)
- Bootstrap 5 et CSS personnalisé (thème verre)

## Lancer le projet en local

Prérequis : le SDK .NET 10.

```bash
dotnet run
```

Au premier démarrage, la base SQLite (`centreformation.db`) est créée et les
migrations sont appliquées automatiquement.

### Données de démonstration (optionnel)

Pour remplir une base vide avec des salles, formateurs, stagiaires,
formations et inscriptions d'exemple :

```bash
# Linux / macOS
CENTREFORMATION_SEED_DEMO=true dotnet run

# Windows (PowerShell)
$env:CENTREFORMATION_SEED_DEMO = "true"; dotnet run
```

Les données ne sont insérées que si la base est encore vide. Aucun compte de
connexion n'est créé par cette option.

### Créer le premier compte Admin

Le mot de passe n'est jamais écrit dans le code : il est lu depuis les
variables d'environnement au moment du provisionnement.

```bash
# Linux / macOS
export CENTREFORMATION_ADMIN_USERNAME="admin"
export CENTREFORMATION_ADMIN_EMAIL="admin@exemple.ma"
export CENTREFORMATION_ADMIN_PASSWORD="<mot de passe fort, 12 caractères minimum>"
dotnet run -- --bootstrap-admin
unset CENTREFORMATION_ADMIN_PASSWORD
```

Sous Windows, la procédure PowerShell complète (saisie masquée du mot de
passe) est décrite dans [docs/authentification.md](docs/authentification.md).
Ensuite, lancez l'application avec `dotnet run` et connectez-vous avec ce
compte. Les comptes créés depuis l'application reçoivent le rôle Employé.

## Structure du projet

```
Models/       Entités métier (Personne, Stagiaire, Employé, Formateur,
              Formation, Salle, Inscription)
Data/         DbContext Entity Framework et données de démonstration
Services/     Règles métier partagées (conflits de salle, capacité,
              réinscription après annulation)
Security/     Rôles, création des rôles et du premier compte Admin
Pages/        Pages Razor (une page = un écran, code associé en C#)
Migrations/   Historique des migrations de la base de données
wwwroot/      Fichiers statiques (CSS du thème verre, JavaScript, Bootstrap)
docs/         Documentation (authentification, captures d'écran)
CentreFormation.Tests/  Tests automatisés xUnit (règles métier, inscriptions,
              autorisations, CRUD) sur bases SQLite isolées
```

## Tests

Le projet `CentreFormation.Tests` contient les tests automatisés (xUnit) :
règles métier de `ReglesCentre` (conflits de salle, disponibilité, capacité),
inscriptions (doublon actif, réinscription après annulation, suppressions
bloquées), autorisations côté serveur (visiteur, Employé, Admin, y compris
les POST directs) et CRUD des stagiaires. Chaque test utilise une base
SQLite isolée (mémoire ou fichier temporaire) : la base réelle
`centreformation.db` n'est jamais touchée.

Prérequis : le SDK .NET 10 (le runner de tests est configuré dans
`global.json`). Depuis la racine du projet :

```bash
dotnet test
```

Les comptes et le mot de passe définis dans le projet de tests sont des
données de test locales, créées uniquement dans la base temporaire des
tests. Ils ne doivent jamais être utilisés en production ni en dehors
de l'environnement de test.

## Configuration

La chaîne de connexion SQLite se trouve dans `appsettings.json`
(`ConnectionStrings:DefaultConnection`). Pour un autre environnement,
surchagez-la par variable d'environnement, par exemple
`ConnectionStrings__DefaultConnection="Data Source=/chemin/centre.db"`.
Ne commitez jamais de secrets : les fichiers `.env`, les bases locales et
`appsettings.Development.json` sont ignorés par Git.
