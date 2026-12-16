# PLAN.md - Portfolio eShopModernizing (source de vérité)
Dernière mise à jour : 2026-12-16
Dépôt : gaetan-nkodo/eShopModernizing-portfolio (origin). upstream = dotnet-architecture/eShopModernizing : ne jamais viser upstream.

## Objectif de carrière
Asseoir le statut senior (preuves publiques et notions expliquées), puis personne ressource en projet, Tech Lead, Architecte.
Règle d'or : ne présenter comme expérience que ce qui a été réellement fait et mesuré.

## Règles du plan
- 5 blocs séquentiels : un bloc terminé et publié avant le suivant.
- Une branche par bloc, tests écrits d'abord, pull request vers main (merge commit), maximum 3 passes de révision.
- Azure : niveau gratuit, suppression des ressources après démonstration. Aucun secret dans l'historique Git.
- Pour chaque notion utilisée : savoir l'expliquer en 2 minutes (définition, fonctionnement, quand l'utiliser ou l'éviter, compromis, exemple vécu), en français puis en anglais.

## Cycle de révision (chaque bloc)
1. Construction : branche dédiée, tests d'abord.
2. Revue architecte : une page de décisions (ADR), un schéma, risques et limites assumées.
3. Revue Tech Lead : tests verts, CI verte, aucun secret, pas de code mort.
4. Revue personne ressource : ligne de CV "action + résultat mesuré", README bilingue FR/EN, mots-clés des offres.
5. Sortie : fusion dans main, publication, mise à jour du CV.

## Bloc 1 - eShop .NET 10, version de référence  [TERMINÉ ET PUBLIÉ]
Livrables réalisés : état Git propre, migration vers net10.0, API GET /api/catalog (pagination par clé, curseur Base64Url, limit 1-100, ProblemDetails RFC 9457), DTO et mapper, OpenAPI 3.1 fixé explicitement, tests organisés en Unit et Integration, test de pagination sur SQL Server avec Testcontainers (image explicite), workflow GitHub Actions (push sur main et pull_request) avec badge, README bilingue FR/EN, journal technique dans eShopLegacyMVCSolution/docs/JOURNAL.fr.md, contrôle des secrets (aucun dans les commits propres ; les clés trouvées appartiennent à l'historique upstream).
Publication : PR #1, #2 et #3 fusionnées, main = 19e65c8, CI verte sur main.
Reporté avant les candidatures : page ADR en anglais avec schéma, évaluation de migration (dépendances à risque et traitement), ligne de CV "action + résultat mesuré", notions expliquées en FR puis EN.
Notions : pagination keyset vs offset, curseur opaque, DTO et mapper, ProblemDetails, OpenAPI, WebApplicationFactory, Testcontainers, GitHub Actions, Conventional Commits.
Note : le gain de performance de la pagination par clé n'est pas encore mesuré ; il le sera à l'atelier 6 du bloc 2.

## Bloc 2 - SQL Server à grande échelle, version intensive  [EN COURS]
Livrables : base de plus de 5 millions de lignes, diagnostic avec Query Store, pagination par clé, rapport RDL (SSRS/PBIRS), chargement SSIS, dossier docs/sql-tuning/ avec plans avant/après et lectures logiques mesurées.
Réflexe de diagnostic : 1 Mesurer, 2 Comparer (Query Store), 3 Chercher la cause, 4 Corriger, 5 Prévenir, puis remesurer.
Ateliers :
 1. Génération de 5 M+ lignes avec distributions asymétriques
 2. Lecture des plans (scan/seek, Key Lookup, lignes estimées vs réelles)
 3. Conception d'index (composite, couvrant INCLUDE, filtré)
 4. Requêtes SARGables et conversions implicites
 5. Parameter sniffing (RECOMPILE, OPTIMIZE FOR, statistiques, forçage de plan Query Store)
 6. Pagination OFFSET vs keyset, mesurée
 7. Verrous, blocage, deadlock, isolation (RCSI, ordre d'accès, transactions courtes)
 8. Chargement SSIS et rapport RDL
Optionnel : tables temporelles, partitionnement, columnstore.
Preuves : tableau de gains mesurés, scripts reproductibles, un ADR par grand choix.

## Bloc 3 - Livraison Azure  [À FAIRE]
Livrables : déploiement App Service avec Azure SQL et Key Vault, télémétrie OpenTelemetry, pipeline Azure DevOps en YAML, infrastructure en Terraform.
Compétences : Azure, DevSecOps, IaC, observabilité. Comble l'écart Terraform du CV.
Notions : Terraform (plan/apply, état), identités managées, secrets, OpenTelemetry (traces, métriques, journaux), health checks.
Précaution : coûts Azure, niveau gratuit, destruction des ressources après démo.

## Bloc 4 - IA appliquée en .NET  [À FAIRE]
Livrables : serveur MCP exposant le catalogue, agent avec Microsoft Agent Framework, jeu de questions d'évaluation.
Compétences : IA générative, agents, fiabilité (évaluation avant production).

## Bloc 5 - Front et accessibilité  [FACULTATIF]
Livrables : liste du catalogue migrée vers Blazor, tests de composants, vérifications WCAG 2.1 AA.
Le CV couvre déjà Blazor et Angular : bloc le plus facile à reporter.

## Trajectoire
Senior : preuves publiques (blocs 1-3). Personne ressource : ADR, revues de code, explications écrites. Tech Lead : guider, arbitrer, planifier. Architecte : standards, compromis, portfolio d'ADR.
Hors blocs : certification AZ-204.

## Reprendre le travail (début de session)
Joindre ce fichier et la sortie de : git status --short ; git branch --show-current ; git log --oneline -8.

## Journal
- 2026-12-16 : bloc 1 partiel fusionné (PR #1, main = 57ea634).
- 2026-12-16 : bloc 1 terminé et publié (PR #2 plan, PR #3 Testcontainers, OpenAPI 3.1, CI, README bilingue ; main = 19e65c8, CI verte).
- 2026-12-16 : bloc 2 démarré.