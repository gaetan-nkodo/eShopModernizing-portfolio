# API Catalogue

## GET /api/catalog

Retourne une page d'articles du catalogue, triés par identifiant croissant, avec une pagination par curseur (keyset).

| Paramètre | Type | Défaut | Description |
|-----------|------|--------|-------------|
| `cursor` | string | aucun | Jeton opaque `nextCursor` de la page précédente. Absent pour la première page. |
| `limit` | entier | 10 | Nombre d'articles par page, de 1 à 100. |

### Réponse 200

```json
{
  "items": [
    {
      "id": 1,
      "name": ".NET Bot Black Hoodie",
      "description": ".NET Bot Black Hoodie",
      "price": 19.5,
      "pictureUri": "/Pics/1.png",
      "catalogTypeId": 2,
      "catalogBrandId": 2,
      "availableStock": 100
    }
  ],
  "nextCursor": "eyJpZCI6M30"
}
```

`nextCursor` vaut `null` sur la dernière page. `pictureUri` est un chemin relatif à l'hôte.

### Réponses 400 (`application/problem+json`)

- `Invalid limit` : `limit` hors de l'intervalle 1 à 100.
- `Invalid cursor` : curseur mal formé ; repartir de la première page.

### Exemple

```powershell
curl.exe -s "https://localhost:5001/api/catalog?limit=3"
curl.exe -s "https://localhost:5001/api/catalog?limit=3&cursor=eyJpZCI6M30"
```

## Contrat OpenAPI

En environnement Development, le document OpenAPI 3.1 est disponible à `/openapi/v1.json`.

## Tests

```powershell
dotnet test eShopPorted.Tests
```

Couverture : curseur, mapper, contrôleur, API de bout en bout (`WebApplicationFactory`) et pagination sur un vrai SQL Server (Testcontainers, nécessite Docker).