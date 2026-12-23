# FormaPlan
Application de gestion de formations et d'inscriptions, développée en TDD.

> 🚧 Projet en cours de développement. Toutes les données sont fictives.

## Objectif
Gérer un catalogue de formations et les inscriptions, avec un conseiller IA
qui recommande des formations selon le besoin exprimé.

## Fonctionnalités
- [ ] Refuser une inscription si la session est complète
- [ ] Refuser une double inscription
- [ ] Consulter et rechercher le catalogue
- [ ] S'inscrire à une session
- [ ] Recevoir des recommandations de l'IA

## Démarche TDD
Chaque règle métier commence par un test qui échoue, suivi du code minimal
pour le faire passer, puis d'un nettoyage.

## Technologies prévues
.NET 10 · Entity Framework Core · SQL Server · Angular · NUnit ·
Microsoft.Extensions.AI · Ollama · GitHub Actions

## Lancer les tests
Prérequis : .NET 10. Depuis le dossier de la solution :

```
dotnet test
```
