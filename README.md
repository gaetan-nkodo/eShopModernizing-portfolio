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

## Limites connues

- L'upload d'image n'est pas offert par conception (« Uploading images not allowed for this version »).
- Affichage du porté sur très grand écran : correction en cours (Bootstrap 4 chargé
  dans le porté, classes héritées de Bootstrap 3 dans le layout).

## Prochaines étapes

1. Baseline de tests (tests de caractérisation du catalogue).
2. Compréhension du parcours catalogue de bout en bout.
3. Refactoring ciblé (interfaces et injection de dépendances).
4. Migration d'`eShopPorted` vers .NET 8.

Périmètre fermé : Docker, cloud et CI/CD sont hors périmètre.

## Journal des décisions

(à compléter au fil des étapes)