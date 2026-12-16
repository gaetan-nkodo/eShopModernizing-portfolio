# eShopModernizing – parcours de modernisation (portfolio)


Projet personnel de modernisation d'une application .NET legacy, basé sur le dépôt
[dotnet-architecture/eShopModernizing](https://github.com/dotnet-architecture/eShopModernizing)
(licence MIT, voir `LICENSE`). Seule la solution `eShopLegacyMVCSolution` est reprise ici.


## Objectif


Démontrer, étape par étape et avec des preuves (code, tests, journal), une démarche de
modernisation : comprendre le legacy, établir un filet de tests, refactoriser,
puis migrer vers une version moderne de .NET.


## Structure (`eShopLegacyMVCSolution/eShopLegacyMVC.sln`)


| Projet | Cible actuelle | Rôle |
|---|---|---|
| `src/eShopLegacyMVC` | .NET Framework 4.8 | Application ASP.NET MVC 5 legacy (référence de comportement, inchangée) |
| `eShopLegacy.Utilities` | netstandard2.0 | Bibliothèque partagée, utilisée par le legacy |
| `eShopPorted` | net10.0 | Version portée vers ASP.NET Core, modernisée |
| `eShopPorted.Tests` | net10.0 | Tests xUnit (unitaires et intégration) |

Lancer l'application portée et les tests :

```powershell
dotnet run --project eShopPorted
dotnet test eShopPorted.Tests
```


## État vérifié


- Tests verts (unitaires, intégration, Testcontainers) sur `net10.0`.
- Legacy et porté : catalogue affiché, CRUD fonctionnel (porté vérifié à la main après la migration).
- Porté : le tableau du catalogue s'affiche avec `@await Html.PartialAsync("CatalogTable", Model.Data)`.
- Porté : `/api/files` renvoie la liste des marques en JSON ; `/Catalog/Index?pageSize=0`
  renvoie une 400 ; `/items/1/pic` renvoie une 404.
- Affichage vérifié sur plusieurs tailles d'écran, legacy et porté, après correction de
  `.esh-header-title` (`font-size: clamp(2rem, 4vw, 4rem)`). Un rechargement forcé
  du navigateur (Ctrl+F5) est nécessaire pour voir un CSS modifié.


## Limites connues


- L'upload d'image n'est pas offert par conception (« Uploading images not allowed for this version »).
- La pagination par curseur est testée sur SQL Server (Testcontainers) ; les autres tests EF Core utilisent SQLite en mémoire.
- `Name` est limité à 50 caractères en base mais n'est pas validé dans le formulaire.
- `PictureFileName` est stocké mais n'est pas utilisé pour construire `PictureUri`.
- `eShopLegacy.Utilities` utilise `BinaryFormatter` : il fonctionne sur .NET Framework mais
  n'est plus pris en charge depuis .NET 9. Seul le legacy s'en sert.


## Parcours réalisé


1. Dépôt personnel avec historique propre.
2. Baseline de tests (tests de caractérisation du catalogue, mock et EF Core).
3. Compréhension du parcours catalogue de bout en bout, tests du contrôleur.
4. Correction ciblée : entrées invalides du catalogue.
5. Nettoyage des dépendances MVC 5 et de `BinaryFormatter` dans `eShopPorted`.
6. Migration d'`eShopPorted` vers net10.0.

Périmètre : Testcontainers (Docker) et une CI GitHub Actions ont été ajoutés au bloc 1 ; le déploiement cloud relève du bloc 3.


## Versions

État de départ :

| Projet | Cible | Points clés |
|---|---|---|
| eShopLegacy.Utilities | .NET Framework 4.8 | Projet classique, sans paquet NuGet |
| src/eShopLegacyMVC | .NET Framework 4.8 | MVC 5, Web API 2, EF 6, Autofac |
| eShopPorted | net48 (projet SDK) | ASP.NET Core 2.2.0, EF Core 2.2.6, Autofac 4.9.1 |

Aucun projet de tests n'existait dans le dépôt d'origine.

État actuel :

| Projet | Cible | Points clés |
|---|---|---|
| eShopLegacy.Utilities | netstandard2.0 | Projet au format SDK |
| src/eShopLegacyMVC | .NET Framework 4.8 | Inchangé |
| eShopPorted | net10.0 | ASP.NET Core, EF Core 10, Autofac via `AutofacServiceProviderFactory`, `Program.cs` minimal |
| eShopPorted.Tests | net10.0 | xunit, EF Core SQLite |


## Constats de caractérisation (tests `eShopPorted.Tests`)


L'application tourne par défaut avec `UseMockData = true` : le service EF (`CatalogService`)
n'est pas exercé en usage normal. Les tests exécutent un même contrat sur les deux
implémentations (mock et EF Core avec SQLite en mémoire).


| Constat | Mock | EF Core | Traitement |
|---|---|---|---|
| `FindCatalogItem` charge marque et type | Non (seulement après une pagination) | Oui | Documenté, non corrigé |
| `RemoveCatalogItem(null)` | Ignoré | `ArgumentNullException` | Le contrôleur ne l'appelle plus avec `null` |
| `PaginatedItemsViewModel` avec `pageSize = 0` | `DivideByZeroException` (ViewModel commun) | idem | Le contrôleur renvoie une 400 |


## Comment fonctionne le catalogue (eShopPorted)


Requête HTTP → `CatalogController` → `ICatalogService` → source de données → vue.


- `CatalogController` : reçoit la requête, appelle le service, renvoie vue, redirection,
  400 ou 404. Il construit `PictureUri` (`/Pics/{Id}.png`).
- `ICatalogService` : contrat (lecture paginée, recherche, création, modification, suppression).
  Deux implémentations choisies par `ApplicationModule` (Autofac) selon `UseMockData` :
  `CatalogServiceMock` (liste en mémoire, instance unique) et `CatalogService` (EF Core,
  une instance par requête).
- Les données de départ viennent de `PreconfiguredData`, aussi utilisées par `HasData` (EF).
- `PaginatedItemsViewModel` transporte la page vers la vue.
- Réglage actuel : `UseMockData = true` dans `appsettings.json`.


## Journal des décisions


- **Historique propre.** Les autres solutions Microsoft du dépôt d'origine contenaient des clés
  Azure et GitHub a bloqué le push. L'historique publié est limité à `eShopLegacyMVCSolution`.
- **SQLite en mémoire pour les tests EF.** Le fournisseur EF InMemory a donné un faux échec ;
  SQLite se comporte comme une vraie base relationnelle.
- **Pagination invalide → 400.** Cohérent avec le contrôleur (id manquant → 400) et sans
  correction silencieuse des paramètres.
- **Suppression d'un id inconnu → redirection vers `Index`.** Même comportement que le mock ;
  la suppression reste sans effet néfaste si on la répète.
- **Méthode « rouge puis vert ».** Chaque correction est précédée d'un test qui échoue et
  décrit le comportement voulu.
- **`PicController` supprimé.** Écrit pour MVC 5, jamais routé par ASP.NET Core
  (`/items/1/pic` renvoie 404), non référencé.
- **`FilesController` en JSON.** `BinaryFormatter` n'est plus pris en charge depuis .NET 9.
- **`eShopLegacy.Utilities` en netstandard2.0.** La bibliothèque est partagée avec le legacy (net48) ;
  un projet moderne ne peut pas référencer un projet net48.
- **Cible net10.0 plutôt que net8.0.** .NET 8 est hors support depuis novembre 2026.
- **Migration sur une branche.** `main` est resté fonctionnel pendant la migration.
- **`Startup` remplacé par un `Program.cs` minimal.** `StartTime` est déplacé dans `AppInfo`
  et initialisé au démarrage : une propriété statique n'est initialisée qu'au premier accès.
- **Pagination par curseur (keyset) plutôt que par décalage.** Pas de doublons ni de trous quand les données changent entre deux pages. Le gain de performance sera mesuré au bloc 2.
- **OpenAPI 3.1 fixé explicitement.** Le contrat ne dépend pas de la version par défaut du paquet.
- **Testcontainers avec une image SQL Server explicite.** Le constructeur sans paramètre de `MsSqlBuilder` est obsolète.
- **Tests rangés en Unit et Integration.** Les tests d'intégration nécessitent Docker.
- **CI sur `push` vers main et sur `pull_request`.** Une branche de travail seule ne lance rien ; une pull request en brouillon lance la CI avant la revue.
- **Contrôle des secrets.** Les clés Azure trouvées par recherche dans l'historique appartiennent à l'historique d'upstream ; aucun commit propre n'en contient.