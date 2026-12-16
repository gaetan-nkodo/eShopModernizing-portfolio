\# API Catalogue



\## GET /api/catalog



Retourne une page d'articles du catalogue, triés par identifiant croissant, avec une pagination par curseur (keyset).



| Paramètre | Type | Défaut | Description |

|-----------|------|--------|-------------|

| `cursor`  | string | aucun | Jeton opaque `nextCursor` de la page précédente. Absent pour la première page. |

| `limit`   | entier | 10 | Nombre d'articles par page, de 1 à 100. |



\### Réponse 200



```json

{

&#x20; "items": \[

&#x20;   {

&#x20;     "id": 1,

&#x20;     "name": ".NET Bot Black Hoodie",

&#x20;     "description": ".NET Bot Black Hoodie",

&#x20;     "price": 19.5,

&#x20;     "pictureUri": "/Pics/1.png",

&#x20;     "catalogTypeId": 2,

&#x20;     "catalogBrandId": 2,

&#x20;     "availableStock": 100

&#x20;   }

&#x20; ],

&#x20; "nextCursor": "eyJpZCI6M30"

}

```



`nextCursor` vaut `null` sur la dernière page. `pictureUri` est un chemin relatif à l'hôte, construit à partir du nom de fichier de l'image.



\### Réponses 400 (`application/problem+json`)



\- `Invalid limit` : `limit` hors de l'intervalle 1 à 100.

\- `Invalid cursor` : curseur mal formé ; il faut repartir de la première page.



\### Exemple



```powershell

curl.exe -s "https://localhost:5001/api/catalog?limit=3"

curl.exe -s "https://localhost:5001/api/catalog?limit=3\&cursor=eyJpZCI6M30"

```



\## Contrat OpenAPI



En environnement Development, le document est disponible à `/openapi/v1.json`.



\## Tests



```powershell

dotnet test eShopPorted.Tests

```



La suite couvre le curseur, le mapper, le contrôleur et l'API de bout en bout (`WebApplicationFactory`, données simulées).

