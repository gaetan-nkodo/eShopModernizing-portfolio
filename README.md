# eShopModernizing – portfolio

[![CI](https://github.com/gaetan-nkodo/eShopModernizing-portfolio/actions/workflows/ci.yml/badge.svg)](https://github.com/gaetan-nkodo/eShopModernizing-portfolio/actions/workflows/ci.yml)

[Français](#français) · [English](#english)

## Français

Modernisation d'une application ASP.NET MVC 5 (.NET Framework 4.8) vers ASP.NET Core sur **.NET 10**, avec des tests comme filet de sécurité. Projet personnel basé sur [dotnet-architecture/eShopModernizing](https://github.com/dotnet-architecture/eShopModernizing) (licence MIT). Seule la solution `eShopLegacyMVCSolution` est reprise.

### Ce que le projet démontre

- Tests de caractérisation du legacy, puis migration vers net10.0.
- Une API catalogue `GET /api/catalog` avec pagination par curseur (keyset), documentée en OpenAPI 3.1 : [documentation](eShopLegacyMVCSolution/docs/catalog-api.md).
- Des tests unitaires et d'intégration, dont un test de pagination sur un vrai SQL Server via Testcontainers.
- Une CI GitHub Actions qui compile et teste à chaque pull request.

### Lancer le projet

```powershell
cd eShopLegacyMVCSolution
dotnet run --project eShopPorted
dotnet test eShopPorted.Tests
```

Les tests d'intégration SQL Server nécessitent Docker.

### Décisions techniques

- **Pagination par curseur plutôt que par décalage :** pas de doublons ni de trous quand les données changent entre deux pages.
- **Testcontainers plutôt que SQLite :** le comportement SQL Server réel est testé, pas une approximation.
- **net10.0 plutôt que net8.0 :** .NET 8 est hors support depuis novembre 2026.

Le journal complet (en français) est dans [eShopLegacyMVCSolution/docs/JOURNAL.fr.md](eShopLegacyMVCSolution/docs/JOURNAL.fr.md).

## English

Modernization of an ASP.NET MVC 5 app (.NET Framework 4.8) to ASP.NET Core on **.NET 10**, with tests as a safety net. Personal project based on [dotnet-architecture/eShopModernizing](https://github.com/dotnet-architecture/eShopModernizing) (MIT license). Only the `eShopLegacyMVCSolution` solution is included.

### What it demonstrates

- Characterization tests on the legacy app, then migration to net10.0.
- A catalog API, `GET /api/catalog`, with keyset (cursor) pagination and an OpenAPI 3.1 contract: [documentation](eShopLegacyMVCSolution/docs/catalog-api.md) (in French).
- Unit and integration tests, including a pagination test against a real SQL Server via Testcontainers.
- A GitHub Actions CI that builds and tests on every pull request.

### Run it

```powershell
cd eShopLegacyMVCSolution
dotnet run --project eShopPorted
dotnet test eShopPorted.Tests
```

The SQL Server integration tests require Docker.

### Key decisions

- **Cursor pagination instead of offset:** no duplicates or gaps when data changes between pages.
- **Testcontainers instead of SQLite:** real SQL Server behavior is tested, not an approximation.
- **net10.0 instead of net8.0:** .NET 8 went out of support in November 2026.

The detailed engineering log (French) is in [eShopLegacyMVCSolution/docs/JOURNAL.fr.md](eShopLegacyMVCSolution/docs/JOURNAL.fr.md).