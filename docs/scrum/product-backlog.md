# Product Backlog

Projet : Gestion d'un centre de formation — Génie Logiciel, Master 1 ISI, ESISA
Équipe : Adib, Kenza, Aya (répartition par spécialité : voir [Organisation Scrum](organisation-scrum.md))

Ce backlog contient uniquement les exigences du cahier des charges.
Les améliorations (valeur ajoutée) seront ajoutées au Sprint 4.

Estimation en points (suite de Fibonacci : 1, 2, 3, 5, 8).
Priorité : MoSCoW (Must = obligatoire dans le cahier des charges).

## Vue d'ensemble

| ID | User Story | Epic | Priorité | Points | Sprint | Responsable |
|----|-----------|------|----------|--------|--------|-------------|
| T01 | Mise en place du projet et du modèle de données | Technique | Must | 5 | 0 | Adib |
| T02 | Analyse : exigences et cas d'utilisation | Conception | Must | 3 | 0 | Aya |
| T03 | Conception : diagramme de classes et modèle relationnel | Conception | Must | 3 | 0 | Adib |
| T04 | Conception : BPMN, séquence, états et activité | Conception | Must | 3 | 0 | Kenza |
| US01 | Créer un compte candidat | Authentification | Must | 3 | 1 | Aya |
| US02 | Se connecter / se déconnecter | Authentification | Must | 2 | 1 | Aya |
| US03 | Accès selon le rôle | Authentification | Must | 3 | 1 | Aya |
| US04 | Créer un compte formateur | Authentification | Must | 3 | 1 | Aya |
| US05 | Ajouter une formation | Formations | Must | 3 | 1 | Kenza |
| US06 | Modifier une formation | Formations | Must | 2 | 1 | Kenza |
| US07 | Consulter le catalogue (responsable) | Formations | Must | 2 | 1 | Kenza |
| US08 | Consulter le catalogue (candidat) | Formations | Must | 3 | 1 | Adib |
| US09 | Créer une session | Sessions | Must | 5 | 2 | Adib |
| US10 | Modifier une session | Sessions | Must | 3 | 2 | Adib |
| US11 | Consulter les sessions planifiées | Sessions | Must | 2 | 2 | Kenza |
| US12 | Soumettre une demande d'inscription | Demandes | Must | 5 | 2 | Kenza |
| US13 | Suivre l'état de mes demandes | Demandes | Must | 3 | 2 | Aya |
| US14 | Consulter les demandes | Demandes | Must | 3 | 3 | Kenza |
| US15 | Valider une demande | Demandes | Must | 8 | 3 | Adib |
| US16 | Refuser une demande avec motif | Demandes | Must | 3 | 3 | Kenza |
| US17 | Voir les inscrits d'une session | Sessions | Must | 2 | 3 | Kenza |
| US18 | Formateur : consulter mes sessions | Espace formateur | Must | 2 | 3 | Aya |
| US19 | Formateur : voir les participants | Espace formateur | Must | 2 | 3 | Aya |

---

## Epic 1 — Authentification et rôles

### US01 — Créer un compte candidat
**En tant que** candidat, **je veux** créer un compte **afin de** soumettre et suivre mes demandes.

Critères d'acceptation :
- [ ] Champs : nom, prénom, email, mot de passe, confirmation du mot de passe
- [ ] L'email est unique et son format est vérifié
- [ ] Le mot de passe est haché (ASP.NET Core Identity), jamais stocké en clair
- [ ] Le rôle « Candidat » est attribué automatiquement

### US02 — Se connecter / se déconnecter
**En tant qu'** utilisateur, **je veux** me connecter **afin d'** accéder aux fonctionnalités de mon rôle.

- [ ] Message clair si l'email ou le mot de passe est incorrect
- [ ] Après connexion, chaque rôle arrive sur son espace
- [ ] Bouton de déconnexion visible dans la barre de navigation

### US03 — Accès selon le rôle
**En tant que** centre, **je veux** que chaque rôle n'accède qu'à ses pages **afin de** protéger les données.

- [ ] Trois rôles : Candidat, Responsable, Formateur
- [ ] Les dossiers de pages sont protégés par rôle (`/Responsable`, `/Candidat`, `/Formateur`)
- [ ] Une page interdite affiche « Accès refusé »
- [ ] Un compte Responsable est créé automatiquement au premier démarrage
- [ ] Le menu n'affiche que les liens du rôle connecté

### US04 — Créer un compte formateur
**En tant que** responsable, **je veux** créer des comptes formateurs **afin de** les affecter aux sessions.

- [ ] Champs : nom, prénom, email, spécialité, mot de passe provisoire
- [ ] Le rôle « Formateur » est attribué
- [ ] Liste des formateurs consultable par le responsable

> Décision de conception : le cahier des charges ne précise pas qui crée les formateurs.
> Nous avons choisi que ce soit le responsable, car il affecte les formateurs aux sessions.

## Epic 2 — Formations

### US05 — Ajouter une formation
**En tant que** responsable, **je veux** ajouter une formation **afin d'** enrichir le catalogue.

- [ ] Champs : code, intitulé, description, durée (heures), tarif (MAD)
- [ ] Le code est unique (message d'erreur sinon)
- [ ] Tous les champs sont obligatoires ; durée et tarif supérieurs à 0
- [ ] Message de confirmation après l'ajout

### US06 — Modifier une formation
**En tant que** responsable, **je veux** modifier une formation **afin de** mettre à jour ses informations.

- [ ] Mêmes validations que l'ajout
- [ ] Le code reste unique

### US07 — Consulter le catalogue (responsable)
**En tant que** responsable, **je veux** voir toutes les formations **afin de** gérer le catalogue.

- [ ] Tableau : code, intitulé, durée, tarif, nombre de sessions
- [ ] Actions : Détails, Modifier

### US08 — Consulter le catalogue (candidat)
**En tant que** candidat, **je veux** consulter les formations **afin de** choisir celle qui me convient.

- [ ] Catalogue visible même sans être connecté
- [ ] Page de détail avec toutes les caractéristiques
- [ ] Bouton « Demander une inscription » (connexion demandée si nécessaire)

## Epic 3 — Sessions

### US09 — Créer une session
**En tant que** responsable, **je veux** créer une session pour une formation **afin d'** organiser les cours.

- [ ] Champs : formation, date de début, date de fin, nombre maximal de participants, formateur
- [ ] Date de fin après la date de début ; date de début dans le futur
- [ ] Nombre maximal supérieur à 0
- [ ] Un formateur ne peut pas avoir deux sessions qui se chevauchent

### US10 — Modifier une session
**En tant que** responsable, **je veux** modifier une session **afin d'** ajuster la planification.

- [ ] Mêmes validations que la création
- [ ] Le nombre maximal ne peut pas être inférieur au nombre d'inscrits

### US11 — Consulter les sessions planifiées
**En tant que** responsable, **je veux** voir les sessions **afin de** suivre la planification.

- [ ] Tableau : formation, dates, formateur, inscrits / maximum, places restantes
- [ ] Filtre par formation

## Epic 4 — Demandes d'inscription

### US12 — Soumettre une demande d'inscription
**En tant que** candidat, **je veux** soumettre une demande **afin de** participer à une formation.

- [ ] Nom, prénom et email préremplis depuis le compte
- [ ] Choix de la formation
- [ ] Case de consentement au traitement des données personnelles (obligatoire)
- [ ] Impossible d'avoir deux demandes actives pour la même formation
- [ ] État initial « En attente », date de la demande enregistrée

### US13 — Suivre l'état de mes demandes
**En tant que** candidat, **je veux** voir l'état de mes demandes **afin de** savoir si je suis inscrit.

- [ ] Liste : formation, date, état (En attente / Validée / Refusée)
- [ ] Si refusée : le motif est affiché
- [ ] Si validée : la session (dates, formateur) est affichée
- [ ] Un candidat ne voit **que ses propres** demandes

### US14 — Consulter les demandes
**En tant que** responsable, **je veux** voir toutes les demandes **afin de** suivre les inscriptions.

- [ ] Tableau : candidat, formation, date, état
- [ ] Filtres par état et par formation

### US15 — Valider une demande
**En tant que** responsable, **je veux** valider une demande en choisissant une session **afin d'** inscrire le candidat.

- [ ] Seules les sessions de la formation demandée, non commencées et avec des places, sont proposées
- [ ] La capacité est vérifiée **côté serveur dans une transaction**
- [ ] Un candidat ne peut pas être inscrit deux fois à la même session
- [ ] L'inscription est enregistrée et l'état passe à « Validée »

### US16 — Refuser une demande avec motif
**En tant que** responsable, **je veux** refuser une demande avec un motif **afin d'** informer le candidat.

- [ ] Motif obligatoire
- [ ] L'état passe à « Refusée »
- [ ] Le candidat voit le motif dans son espace (US13)

### US17 — Voir les inscrits d'une session
**En tant que** responsable, **je veux** voir les inscrits d'une session **afin de** la vérifier.

- [ ] Nom, prénom, email, date d'inscription
- [ ] Compteur inscrits / maximum

## Epic 5 — Espace formateur

### US18 — Consulter mes sessions
**En tant que** formateur, **je veux** voir les sessions qui me sont affectées **afin de** préparer mes cours.

- [ ] Seulement ses propres sessions, triées par date

### US19 — Voir les participants de ma session
**En tant que** formateur, **je veux** voir les participants de ma session **afin de** connaître mon groupe.

- [ ] Accès refusé si la session n'est pas la sienne

---

## Règles métier (conditions d'inscription)

Le cahier des charges demande de « vérifier les conditions d'inscription » sans les définir.
Nous avons retenu les règles suivantes :

| Code | Règle |
|------|-------|
| RM01 | Un candidat ne peut pas avoir deux demandes « En attente » ou « Validée » pour la même formation |
| RM02 | Une demande est validée uniquement dans une session de la formation demandée |
| RM03 | La session choisie ne doit pas avoir commencé |
| RM04 | Le nombre d'inscrits d'une session ne dépasse jamais son nombre maximal |
| RM05 | Un refus doit toujours avoir un motif |
| RM06 | Un formateur ne peut pas avoir deux sessions qui se chevauchent |
| RM07 | Le consentement au traitement des données est obligatoire pour soumettre une demande |
