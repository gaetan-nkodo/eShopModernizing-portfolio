# eShopModernizing – parcours de modernisation (portfolio)

Projet personnel de modernisation d'une application .NET legacy, basé sur le dépôt
[dotnet-architecture/eShopModernizing](https://github.com/dotnet-architecture/eShopModernizing)
(licence MIT, voir `LICENSE`). Seule la solution `eShopLegacyMVCSolution` est reprise ici.

## Objectif

Démontrer, étape par étape et avec des preuves (code, tests, journal), une démarche de
modernisation : comprendre le legacy, établir un filet de tests, refactoriser,
puis migrer vers une version moderne de .NET.

## Structure (`eShopLegacyMVCSolution/eShopLegacyMVC.sln`)

| Projet | Rôle |
|---|---|
| `src/eShopLegacyMVC` | Application ASP.NET MVC 5 legacy (référence de comportement) |
| `eShopLegacy.Utilities` | Bibliothèque partagée |
| `eShopPorted` | Version portée vers ASP.NET Core |

## État vérifié

- Solution compilée sans avertissement dans Visual Studio (Générer > Générer la solution).
- Legacy et porté : catalogue affiché, CRUD fonctionnel.
- Porté : le tableau du catalogue s'affiche avec `@await Html.PartialAsync("CatalogTable", Model.Data)`.
- Affichage vérifié sur plusieurs tailles d'écran, legacy et porté, après correction de
  `.esh-header-title` (`font-size: clamp(2rem, 4vw, 4rem)`). Un rechargement forcé
  du navigateur (Ctrl+F5) est nécessaire pour voir un CSS modifié.

## Limites connues

- L'upload d'image n'est pas offert par conception (« Uploading images not allowed for this version »).

## Prochaines étapes

1. Baseline de tests (tests de caractérisation du catalogue).
2. Compréhension du parcours catalogue de bout en bout.
3. Refactoring ciblé (interfaces et injection de dépendances).
4. Migration d'`eShopPorted` vers .NET 8.

Périmètre fermé : Docker, cloud et CI/CD sont hors périmètre.

## Versions relevées (état de départ)

| Projet | Cible | Points clés |
|---|---|---|
| eShopLegacy.Utilities | .NET Framework 4.8 | Projet classique, sans paquet NuGet |
| src/eShopLegacyMVC | .NET Framework 4.8 | MVC 5, Web API 2, EF 6, Autofac |
| eShopPorted | net48 (projet SDK) | ASP.NET Core 2.2.0, EF Core 2.2.6, Autofac 4.9.1 |

Aucun projet de tests n'existe dans le dépôt d'origine.

## Constats de caractérisation (tests `eShopPorted.Tests`)

L'application tourne par défaut avec `UseMockData = true` : le service EF (`CatalogService`)
n'est pas exercé en usage normal. Les tests exécutent un même contrat sur les deux
implémentations (mock et EF Core avec SQLite en mémoire).

| Constat | Mock | EF Core |
|---|---|---|
| `FindCatalogItem` charge marque et type | Non (seulement après une pagination) | Oui |
| `RemoveCatalogItem(null)` | Ignoré | `ArgumentNullException` |
| `PaginatedItemsViewModel` avec `pageSize = 0` | `DivideByZeroException` (ViewModel commun) | idem |

Autres observations non testées : `Name` limité à 50 caractères en base mais non validé dans
le formulaire ; `PictureFileName` stocké mais non utilisé pour construire `PictureUri`.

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