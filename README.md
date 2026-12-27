# Gestion d'un centre de formation

Projet du module Génie Logiciel – Master 1 Ingénierie des Systèmes d'Information, ESISA
Enseignant : Pr. Abderrahim Benabbou

## Description
Application web qui permet à un centre de formation de gérer ses formations,
ses sessions et les inscriptions des candidats.
Rôles : candidat, responsable du centre, formateur.

## Technologies
- ASP.NET Core Razor Pages (.NET 10, C#) – Visual Studio
- Entity Framework Core – SQL Server (LocalDB en développement)
- ASP.NET Core Identity – authentification et rôles
- Bootstrap 5 – interface
- Git / GitHub – méthode Agile Scrum (Issues, Milestones, Projects, Pull Requests)

## Équipe Scrum
| Membre | GitHub | Rôle Scrum |
|--------|--------|------------|
| Adib | [@Adib008](https://github.com/Adib008) | Développeur – PO au Sprint 0 |
| Kenza | [@kenzaelouaghlidi](https://github.com/kenzaelouaghlidi) | Développeuse – Scrum Master au Sprint 0 |
| Aya | [@ayabenyahia](https://github.com/ayabenyahia) | Développeuse |

Les rôles de Product Owner et de Scrum Master tournent à chaque sprint
(voir [Organisation Scrum](docs/scrum/organisation-scrum.md)).

Tableau Scrum : [Scrum - Gestion du centre de formation](https://github.com/users/Adib008/projects/5)

## Documentation
| Document | Contenu |
|----------|---------|
| [Product Backlog](docs/scrum/product-backlog.md) | User Stories, critères d'acceptation, règles métier |
| [Organisation Scrum](docs/scrum/organisation-scrum.md) | Rôles, sprints, cérémonies, Definition of Done |
| [Processus BPMN](docs/analyse/01-bpmn-inscription.md) | Processus d'inscription et de planification |
| [Diagramme d'exigences](docs/analyse/02-diagramme-exigences.md) | Exigences et traçabilité |
| [Cas d'utilisation](docs/analyse/03-cas-utilisation.md) | Diagramme et fiches descriptives |
| [Diagramme de classes](docs/conception/01-diagramme-classes.md) | Modèle du domaine et modèle relationnel |
| [Diagrammes de séquence](docs/conception/02-sequence-valider-demande.md) | Valider et soumettre une demande |
| [Diagrammes d'états et d'activité](docs/conception/03-etats-demande.md) | Cycle de vie d'une demande |

## Stratégie de branches
- `main` : version stable, mise à jour à la fin de chaque sprint (Sprint Review)
- `develop` : intégration du travail de l'équipe
- `feature/USxx-nom` : une branche par User Story, fusionnée dans `develop` par Pull Request

## Organisation du dépôt
- `docs/analyse` : BPMN, diagramme d'exigences, cas d'utilisation
- `docs/conception` : diagrammes de classes, de séquence, d'états
- `docs/scrum` : Product Backlog, organisation, Sprint Planning et Review
- `src` : code source de l'application

## Lancer le projet
1. Ouvrir `src/GestionCentreFormation/GestionCentreFormation.slnx` dans Visual Studio 2026 (requis pour .NET 10)
2. Lancer l'application (F5) : la base de données est créée automatiquement au premier démarrage
3. Se connecter avec le compte de démonstration du responsable :
   `responsable@centre.ma` / `Responsable@2026`
