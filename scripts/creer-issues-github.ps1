# Crée les labels, milestones et issues du Product Backlog sur GitHub.
# Prérequis : GitHub CLI installé (https://cli.github.com) puis : gh auth login
# Utilisation (dans le dossier du dépôt) : powershell -ExecutionPolicy Bypass -File scripts\creer-issues-github.ps1
$ErrorActionPreference = 'Stop'
# Le nom du dépôt est détecté automatiquement (lancer le script dans le dossier du dépôt)
$repo = gh repo view --json nameWithOwner --jq '.nameWithOwner'
Write-Host "Dépôt : $repo"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

# Labels
gh label create 'candidat' --color '1D76DB' --description 'Fonctionnalité du candidat' --repo $repo --force
gh label create 'responsable' --color '0E8A16' --description 'Fonctionnalité du responsable' --repo $repo --force
gh label create 'formateur' --color '5319E7' --description 'Fonctionnalité du formateur' --repo $repo --force
gh label create 'auth' --color 'D93F0B' --description 'Authentification et rôles' --repo $repo --force
gh label create 'technique' --color 'BFD4F2' --description 'Tâche technique' --repo $repo --force
gh label create 'conception' --color 'FBCA04' --description 'Analyse et conception UML' --repo $repo --force
gh label create 'user-story' --color 'C5DEF5' --description 'User Story Scrum' --repo $repo --force

# Milestones (un par sprint)
$existants = gh api "repos/$repo/milestones?state=all" --jq '.[].title'
if ($existants -notcontains 'Sprint 0 - Préparation') { gh api "repos/$repo/milestones" -f title='Sprint 0 - Préparation' | Out-Null }
if ($existants -notcontains 'Sprint 1 - Authentification et catalogue') { gh api "repos/$repo/milestones" -f title='Sprint 1 - Authentification et catalogue' | Out-Null }
if ($existants -notcontains 'Sprint 2 - Sessions et demandes') { gh api "repos/$repo/milestones" -f title='Sprint 2 - Sessions et demandes' | Out-Null }
if ($existants -notcontains 'Sprint 3 - Traitement et espace formateur') { gh api "repos/$repo/milestones" -f title='Sprint 3 - Traitement et espace formateur' | Out-Null }
if ($existants -notcontains 'Sprint 4 - Valeur ajoutée et finition') { gh api "repos/$repo/milestones" -f title='Sprint 4 - Valeur ajoutée et finition' | Out-Null }

# Issues
$body = @'
Créer le modèle de données et la configuration technique.

- [ ] Entités : Utilisateur, Formation, Session, DemandeInscription, Inscription
- [ ] DbContext Entity Framework Core + SQL Server LocalDB
- [ ] ASP.NET Core Identity avec les rôles Candidat, Responsable, Formateur
- [ ] Données de démonstration (seed)
- [ ] Première migration

**Estimation :** 5 points  
**Responsable :** Adib
'@
gh issue create --repo $repo --title 'T01 - Mise en place du projet et du modèle de données' --body $body --label 'technique' --milestone 'Sprint 0 - Préparation'
$body = @'
Produire les documents d'analyse dans `docs/analyse`.

- [ ] Diagramme d'exigences et traçabilité
- [ ] Diagramme de cas d'utilisation et fiches descriptives

**Estimation :** 3 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'T02 - Analyse : exigences et cas d''utilisation' --body $body --label 'conception' --milestone 'Sprint 0 - Préparation'
$body = @'
Produire le modèle statique dans `docs/conception`.

- [ ] Diagramme de classes
- [ ] Modèle relationnel

**Estimation :** 3 points  
**Responsable :** Adib
'@
gh issue create --repo $repo --title 'T03 - Conception : diagramme de classes et modèle relationnel' --body $body --label 'conception' --milestone 'Sprint 0 - Préparation'
$body = @'
Produire les modèles dynamiques.

- [ ] Processus BPMN (`docs/analyse`)
- [ ] Diagrammes de séquence
- [ ] Diagrammes d'états et d'activité

**Estimation :** 3 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'T04 - Conception : BPMN, séquence, états et activité' --body $body --label 'conception' --milestone 'Sprint 0 - Préparation'
$body = @'
**En tant que** candidat, **je veux** créer un compte **afin de** soumettre et suivre mes demandes.

Critères d'acceptation :
- [ ] Champs : nom, prénom, email, mot de passe, confirmation du mot de passe
- [ ] L'email est unique et son format est vérifié
- [ ] Le mot de passe est haché (ASP.NET Core Identity), jamais stocké en clair
- [ ] Le rôle « Candidat » est attribué automatiquement

**Estimation :** 3 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US01 - Créer un compte candidat' --body $body --label 'auth,candidat,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant qu'** utilisateur, **je veux** me connecter **afin d'** accéder aux fonctionnalités de mon rôle.

- [ ] Message clair si l'email ou le mot de passe est incorrect
- [ ] Après connexion, chaque rôle arrive sur son espace
- [ ] Bouton de déconnexion visible dans la barre de navigation

**Estimation :** 2 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US02 - Se connecter / se déconnecter' --body $body --label 'auth,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** centre, **je veux** que chaque rôle n'accède qu'à ses pages **afin de** protéger les données.

- [ ] Trois rôles : Candidat, Responsable, Formateur
- [ ] Les dossiers de pages sont protégés par rôle (`/Responsable`, `/Candidat`, `/Formateur`)
- [ ] Une page interdite affiche « Accès refusé »
- [ ] Un compte Responsable est créé automatiquement au premier démarrage
- [ ] Le menu n'affiche que les liens du rôle connecté

**Estimation :** 3 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US03 - Accès selon le rôle' --body $body --label 'auth,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** responsable, **je veux** créer des comptes formateurs **afin de** les affecter aux sessions.

- [ ] Champs : nom, prénom, email, spécialité, mot de passe provisoire
- [ ] Le rôle « Formateur » est attribué
- [ ] Liste des formateurs consultable par le responsable

> Décision de conception : le cahier des charges ne précise pas qui crée les formateurs.
> Nous avons choisi que ce soit le responsable, car il affecte les formateurs aux sessions.

**Estimation :** 3 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US04 - Créer un compte formateur' --body $body --label 'auth,responsable,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** responsable, **je veux** ajouter une formation **afin d'** enrichir le catalogue.

- [ ] Champs : code, intitulé, description, durée (heures), tarif (MAD)
- [ ] Le code est unique (message d'erreur sinon)
- [ ] Tous les champs sont obligatoires ; durée et tarif supérieurs à 0
- [ ] Message de confirmation après l'ajout

**Estimation :** 3 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US05 - Ajouter une formation' --body $body --label 'responsable,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** responsable, **je veux** modifier une formation **afin de** mettre à jour ses informations.

- [ ] Mêmes validations que l'ajout
- [ ] Le code reste unique

**Estimation :** 2 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US06 - Modifier une formation' --body $body --label 'responsable,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** responsable, **je veux** voir toutes les formations **afin de** gérer le catalogue.

- [ ] Tableau : code, intitulé, durée, tarif, nombre de sessions
- [ ] Actions : Détails, Modifier

**Estimation :** 2 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US07 - Consulter le catalogue (responsable)' --body $body --label 'responsable,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** candidat, **je veux** consulter les formations **afin de** choisir celle qui me convient.

- [ ] Catalogue visible même sans être connecté
- [ ] Page de détail avec toutes les caractéristiques
- [ ] Bouton « Demander une inscription » (connexion demandée si nécessaire)

**Estimation :** 3 points  
**Responsable :** Adib
'@
gh issue create --repo $repo --title 'US08 - Consulter le catalogue (candidat)' --body $body --label 'candidat,user-story' --milestone 'Sprint 1 - Authentification et catalogue'
$body = @'
**En tant que** responsable, **je veux** créer une session pour une formation **afin d'** organiser les cours.

- [ ] Champs : formation, date de début, date de fin, nombre maximal de participants, formateur
- [ ] Date de fin après la date de début ; date de début dans le futur
- [ ] Nombre maximal supérieur à 0
- [ ] Un formateur ne peut pas avoir deux sessions qui se chevauchent

**Estimation :** 5 points  
**Responsable :** Adib
'@
gh issue create --repo $repo --title 'US09 - Créer une session' --body $body --label 'responsable,user-story' --milestone 'Sprint 2 - Sessions et demandes'
$body = @'
**En tant que** responsable, **je veux** modifier une session **afin d'** ajuster la planification.

- [ ] Mêmes validations que la création
- [ ] Le nombre maximal ne peut pas être inférieur au nombre d'inscrits

**Estimation :** 3 points  
**Responsable :** Adib
'@
gh issue create --repo $repo --title 'US10 - Modifier une session' --body $body --label 'responsable,user-story' --milestone 'Sprint 2 - Sessions et demandes'
$body = @'
**En tant que** responsable, **je veux** voir les sessions **afin de** suivre la planification.

- [ ] Tableau : formation, dates, formateur, inscrits / maximum, places restantes
- [ ] Filtre par formation

**Estimation :** 2 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US11 - Consulter les sessions planifiées' --body $body --label 'responsable,user-story' --milestone 'Sprint 2 - Sessions et demandes'
$body = @'
**En tant que** candidat, **je veux** soumettre une demande **afin de** participer à une formation.

- [ ] Nom, prénom et email préremplis depuis le compte
- [ ] Choix de la formation
- [ ] Case de consentement au traitement des données personnelles (obligatoire)
- [ ] Impossible d'avoir deux demandes actives pour la même formation
- [ ] État initial « En attente », date de la demande enregistrée

**Estimation :** 5 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US12 - Soumettre une demande d''inscription' --body $body --label 'candidat,user-story' --milestone 'Sprint 2 - Sessions et demandes'
$body = @'
**En tant que** candidat, **je veux** voir l'état de mes demandes **afin de** savoir si je suis inscrit.

- [ ] Liste : formation, date, état (En attente / Validée / Refusée)
- [ ] Si refusée : le motif est affiché
- [ ] Si validée : la session (dates, formateur) est affichée
- [ ] Un candidat ne voit **que ses propres** demandes

**Estimation :** 3 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US13 - Suivre l''état de mes demandes' --body $body --label 'candidat,user-story' --milestone 'Sprint 2 - Sessions et demandes'
$body = @'
**En tant que** responsable, **je veux** voir toutes les demandes **afin de** suivre les inscriptions.

- [ ] Tableau : candidat, formation, date, état
- [ ] Filtres par état et par formation

**Estimation :** 3 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US14 - Consulter les demandes' --body $body --label 'responsable,user-story' --milestone 'Sprint 3 - Traitement et espace formateur'
$body = @'
**En tant que** responsable, **je veux** valider une demande en choisissant une session **afin d'** inscrire le candidat.

- [ ] Seules les sessions de la formation demandée, non commencées et avec des places, sont proposées
- [ ] La capacité est vérifiée **côté serveur dans une transaction**
- [ ] Un candidat ne peut pas être inscrit deux fois à la même session
- [ ] L'inscription est enregistrée et l'état passe à « Validée »

**Estimation :** 8 points  
**Responsable :** Adib
'@
gh issue create --repo $repo --title 'US15 - Valider une demande' --body $body --label 'responsable,user-story' --milestone 'Sprint 3 - Traitement et espace formateur'
$body = @'
**En tant que** responsable, **je veux** refuser une demande avec un motif **afin d'** informer le candidat.

- [ ] Motif obligatoire
- [ ] L'état passe à « Refusée »
- [ ] Le candidat voit le motif dans son espace (US13)

**Estimation :** 3 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US16 - Refuser une demande avec motif' --body $body --label 'responsable,user-story' --milestone 'Sprint 3 - Traitement et espace formateur'
$body = @'
**En tant que** responsable, **je veux** voir les inscrits d'une session **afin de** la vérifier.

- [ ] Nom, prénom, email, date d'inscription
- [ ] Compteur inscrits / maximum

**Estimation :** 2 points  
**Responsable :** Kenza
'@
gh issue create --repo $repo --title 'US17 - Voir les inscrits d''une session' --body $body --label 'responsable,user-story' --milestone 'Sprint 3 - Traitement et espace formateur'
$body = @'
**En tant que** formateur, **je veux** voir les sessions qui me sont affectées **afin de** préparer mes cours.

- [ ] Seulement ses propres sessions, triées par date

**Estimation :** 2 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US18 - Formateur : consulter mes sessions' --body $body --label 'formateur,user-story' --milestone 'Sprint 3 - Traitement et espace formateur'
$body = @'
**En tant que** formateur, **je veux** voir les participants de ma session **afin de** connaître mon groupe.

- [ ] Accès refusé si la session n'est pas la sienne

**Estimation :** 2 points  
**Responsable :** Aya
'@
gh issue create --repo $repo --title 'US19 - Formateur : voir les participants' --body $body --label 'formateur,user-story' --milestone 'Sprint 3 - Traitement et espace formateur'

Write-Host 'Termine : labels, milestones et issues crees.'
