# Gestion d’un centre de formation

**ESISA Fès** · Master 1 Ingénierie des systèmes d’information · Projet de génie logiciel

Cette application web réunit le catalogue des formations, le planning des sessions et le suivi des inscriptions d’un centre de formation.

Une candidate choisit une **formation**, par exemple *Bases de la cybersécurité*. Le centre peut la proposer à plusieurs dates. Chaque **session** a son formateur et sa capacité d’accueil. Une place est réservée lorsque le responsable valide la demande pour une session précise.

[Démarrage local](#démarrage-local) · [Choix techniques](#choix-techniques) · [Documentation](#documentation) · [Tableau Scrum](https://github.com/users/Adib008/projects/5)

## Du catalogue à l’inscription

Le catalogue est public. Chaque fiche indique le programme, la durée, le tarif en dirhams et les prochaines sessions.

| Espace | Fonctions principales |
| --- | --- |
| **Candidat** | Suivre ses demandes et retrouver les dates de la session retenue ou le motif d’un refus. |
| **Responsable** | Créer les comptes des formateurs, planifier les sessions, valider les demandes et consulter le journal d’audit. |
| **Formateur** | Consulter ses prochaines sessions et la liste des participants de chaque groupe. |

> **Branche `develop` en cours d’intégration**
>
> Le bouton **Demander une inscription** est encore désactivé dans le catalogue. L’accueil du responsable et le traitement des refus restent à intégrer. Les [cas d’utilisation](docs/analyse/03-cas-utilisation.md) décrivent le parcours complet prévu.

## Démarrage local

Sous **Windows**, installez **Git**, le [SDK .NET 10](https://dotnet.microsoft.com/fr-fr/download/dotnet/10.0) et [SQL Server Express LocalDB](https://learn.microsoft.com/fr-fr/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver17).

### Avec PowerShell

```powershell
git clone --branch develop https://github.com/Adib008/gestion-centre-formation.git
Set-Location gestion-centre-formation/src/GestionCentreFormation/GestionCentreFormation
dotnet restore
dotnet run --launch-profile https
```

### Avec Visual Studio 2026

Clonez la branche `develop`, ouvrez la [solution](src/GestionCentreFormation/GestionCentreFormation.slnx), sélectionnez le profil `https` et appuyez sur **F5**.

### Première visite

Au premier lancement, [l’application initialise la base](src/GestionCentreFormation/GestionCentreFormation/Data/DonneesInitiales.cs) `GestionCentreFormation` et applique les migrations. Une base neuve contient trois rôles, quatre formations et quatre comptes de démonstration réservés aux essais locaux.

1. Ouvrez le [catalogue local](https://localhost:7126/Catalogue) et recherchez `SEC-110`. La fiche *Bases de la cybersécurité* indique **24 heures** et **3 000 MAD**.
2. Choisissez **Créer un compte** et saisissez des données fictives. Vous obtenez le rôle *Candidat*.
3. Ouvrez **Mes demandes**. La liste doit être vide.
4. Avec ce même compte, ouvrez le [journal d’audit local](https://localhost:7126/Responsable/Journal). La page **Accès refusé** doit s’afficher.

Les liens utilisent le port `7126` du [profil HTTPS](src/GestionCentreFormation/GestionCentreFormation/Properties/launchSettings.json). En cas d’alerte du navigateur, vérifiez le [certificat de développement](https://learn.microsoft.com/fr-fr/dotnet/core/tools/dotnet-dev-certs).

## Choix techniques

Nous utilisons **ASP.NET Core Razor Pages** (C#) et **Bootstrap 5** pour l’interface, **Entity Framework Core** pour accéder à SQL Server et **ASP.NET Core Identity** pour gérer les comptes.

### Comment attribuer la dernière place ?

Deux demandes peuvent arriver pour la dernière place. Lors de la [validation](src/GestionCentreFormation/GestionCentreFormation/Pages/Responsable/Demandes/Valider.cshtml.cs), le serveur vérifie la capacité, enregistre l’inscription et met à jour la demande dans une même transaction SQL de niveau `Serializable`.

La [planification](src/GestionCentreFormation/GestionCentreFormation/Services/ReglesSession.cs) empêche aussi d’affecter un formateur à deux sessions qui se chevauchent.

### Qui peut consulter une liste de participants ?

Deux formateurs ont le même rôle, mais chacun ne voit que ses groupes. Le serveur vérifie le [rôle de l’utilisateur](src/GestionCentreFormation/GestionCentreFormation/Program.cs), puis son [affectation à la session](src/GestionCentreFormation/GestionCentreFormation/Pages/Formateur/Sessions/Participants.cshtml.cs). De même, [Mes demandes](src/GestionCentreFormation/GestionCentreFormation/Pages/Candidat/Demandes/Index.cshtml.cs) ne renvoie que les demandes du candidat connecté.

### Que conserve le journal d’audit ?

Le [journal du responsable](src/GestionCentreFormation/GestionCentreFormation/Pages/Responsable/Journal/Index.cshtml) conserve le résultat des tentatives de connexion sans enregistrer les mots de passe. Il affiche les échecs et les blocages sur 24 heures. Un [intercepteur EF Core](src/GestionCentreFormation/GestionCentreFormation/Data/AuditInterceptor.cs) y ajoute les changements apportés aux formations, sessions, demandes et inscriptions.

## Documentation

| Sujet | Documents |
| --- | --- |
| Besoins et parcours des utilisateurs | [Exigences](docs/analyse/02-diagramme-exigences.md) · [Cas d’utilisation](docs/analyse/03-cas-utilisation.md) |
| Modèle de données | [Diagramme de classes](docs/conception/01-diagramme-classes.md) |
| Critères d’acceptation et sept règles métier | [Product Backlog](docs/scrum/product-backlog.md) |
| Sprints, rôles et revues | [Organisation Scrum](docs/scrum/organisation-scrum.md) |

## Équipe

Projet encadré par le **Pr. Abderrahim Benabbou** à l’ESISA, Fès.

| Membre | Périmètre de travail |
| --- | --- |
| [Adib](https://github.com/Adib008) | Modèle de données, planification, validation des inscriptions et indicateurs de suivi |
| [Kenza](https://github.com/kenzaelouaghlidi) | Gestion des formations, traitement des demandes, listes d’inscrits et exports |
| [Aya](https://github.com/ayabenyahia) | Analyse des exigences, authentification, contrôle des accès et journal d’audit |

Les rôles de Product Owner et de Scrum Master tournent à chaque sprint. Un autre membre du trinôme relit chaque [pull request](https://github.com/Adib008/gestion-centre-formation/pulls) avant la fusion dans `develop`. Nous réservons `main` aux versions stables.
