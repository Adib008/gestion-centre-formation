# Organisation Scrum

## Équipe

L'équipe est débutante en Scrum : les rôles tournent à chaque sprint pour que chacun apprenne.
Tout le monde est aussi développeur.

| Sprint | Product Owner | Scrum Master |
|--------|---------------|--------------|
| Sprint 0 | Adib | Kenza |
| Sprint 1 | Kenza | Aya |
| Sprint 2 | Aya | Adib |
| Sprint 3 | Adib | Kenza |
| Sprint 4 | Kenza | Aya |

## Répartition par spécialité

Les tâches sont réparties selon le parcours de chaque membre, avec un nombre de commits proche.

| Membre | Spécialité (Master 2) | Domaine dans le projet |
|--------|-----------------------|------------------------|
| Adib | Surveillance et sûreté des systèmes par analyse de données (Aix-Marseille Université) | Modèle de données, intégrité, contrôle de la capacité, indicateurs de suivi |
| Kenza | Surveillance et sûreté des systèmes par analyse de données (Aix-Marseille Université) | Gestion des données métier (formations, sessions, demandes), suivi, exports |
| Aya | Cybersécurité (Université Lumière Lyon 2) | Authentification, rôles, contrôle d'accès, protection des données personnelles |

### Plan des commits

| Sprint | Adib | Kenza | Aya |
|--------|------|-------|-----|
| 0 | Backlog et organisation · Diagramme de classes · Script GitHub | Processus BPMN · Séquence, états et activité · Modèles de sprint | Diagramme d'exigences · Cas d'utilisation · README |
| 1 | Modèle de données (T01) · Migration initiale · Catalogue public (US08) | Accueil et tableau de bord · Ajout et modification des formations (US05, US06) · Liste et détail (US07) | Identity, rôles et données initiales (US03) · Création de compte et connexion (US01, US02) · Comptes formateurs (US04) |
| 2 | Règles de cohérence des sessions · Création (US09) · Modification (US10) | Liste des sessions (US11) · Service de demande · Formulaire de demande (US12) | Mes demandes (US13) · Contrôle du propriétaire d'une demande · En-têtes de sécurité HTTP |
| 3 | Service de validation en transaction (US15) · Page de validation · Tests unitaires du service | Liste des demandes (US14) · Refus avec motif (US16) · Inscrits d'une session (US17) | Mes sessions (US18) · Participants avec contrôle d'accès (US19) · Tests des autorisations |
| 4 | Indicateurs de suivi (taux de remplissage, sessions à risque) · Finition | Statistiques et export CSV/PDF · Finition | Journal d'audit · Droits sur les données personnelles · Finition |

Total prévu : environ 14 commits par membre.

## Planning des sprints

| Sprint | Objectif | Contenu |
|--------|----------|---------|
| 0 | Préparer le projet | Backlog, analyse, conception, modèle de données |
| 1 | Authentification et catalogue | US01 à US08 |
| 2 | Sessions et demandes | US09 à US13 |
| 3 | Traitement des demandes et espace formateur | US14 à US19 |
| 4 | Valeur ajoutée et finition | Tableau de bord, tests, interface, soutenance |

Les sessions sont faites au Sprint 2, avant la validation des demandes (Sprint 3),
car on ne peut pas valider une demande sans session.

## Cérémonies

| Cérémonie | Quand | Trace dans le dépôt |
|-----------|-------|---------------------|
| Sprint Planning | Début du sprint | `docs/scrum/sprint-X.md` (stories choisies) |
| Daily Scrum | Message court sur le groupe (fait hier / aujourd'hui / blocage) | — |
| Sprint Review | Fin du sprint, démonstration | `docs/scrum/sprint-X.md` (ce qui est terminé) |
| Rétrospective | Après la review | `docs/scrum/sprint-X.md` (à garder / à améliorer) |

## Outils GitHub

- **Issues** : une issue par User Story, avec ses critères d'acceptation en cases à cocher
- **Labels** : `candidat`, `responsable`, `formateur`, `auth`, `technique`, `conception`
- **Milestones** : un milestone par sprint
- **Projects** : tableau *Backlog / À faire / En cours / En revue / Terminé*
- **Branches** : `main` (stable, fin de sprint), `develop` (intégration), `feature/USxx-nom`
- **Pull Requests** : vers `develop`, relue et approuvée par un autre membre ; le texte contient `Closes #numéro` pour fermer l'issue automatiquement

## Definition of Done

Une User Story est terminée quand :

1. Tous ses critères d'acceptation sont cochés
2. Le code compile sans erreur dans Visual Studio
3. La fonctionnalité a été testée manuellement avec le bon rôle
4. Le code est dans une Pull Request relue et approuvée par un autre membre
5. La Pull Request est fusionnée dans `develop` et l'issue est fermée

## Convention des commits

Format : `type(USxx): description`

| Type | Utilisation |
|------|-------------|
| `feat` | Nouvelle fonctionnalité |
| `fix` | Correction |
| `docs` | Documentation |
| `refactor` | Amélioration du code sans changer le comportement |
| `test` | Tests |

Exemple : `feat(US05): ajout du formulaire de création d'une formation`
