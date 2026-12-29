# Guide de démonstration

Scénario conseillé pour la soutenance : environ 10 minutes, en suivant le parcours d'une candidate du début à la fin.

## 1. Préparation (avant la soutenance)

1. Ouvrir la solution `src/GestionCentreFormation/GestionCentreFormation.slnx` dans Visual Studio 2026.
2. Lancer avec ▶. Au premier démarrage, la base SQL Server LocalDB est créée, les migrations sont appliquées et les données de démonstration sont ajoutées (`Data/DonneesInitiales.cs`).
3. Vérifier que la page d'accueil s'ouvre sur `https://localhost:7126`.

### Comptes de démonstration

Ces comptes sont créés par les données initiales. Ils servent seulement à la démonstration : il faut les changer avant une mise en production.

| Rôle | Adresse électronique | Mot de passe |
|------|----------------------|--------------|
| Responsable du centre | `responsable@centre.ma` | `Responsable@2026` |
| Formatrice (Salma Bennani, développement web) | `formateur1@centre.ma` | `Formateur@2026` |
| Formateur (Youssef Tazi, data et IA) | `formateur2@centre.ma` | `Formateur@2026` |
| Candidate (Imane El Idrissi) | `candidat@centre.ma` | `Candidat@2026` |

## 2. Scénario

### Étape 1 — Visiteur et candidate (US01, US02, US08, US12, RM01, RM07)
1. Sans être connecté, ouvrir **Catalogue** : les formations sont visibles par tous.
2. Ouvrir une formation, puis **Demander une inscription** : l'application demande de se connecter.
3. Se connecter avec le compte de la candidate.
4. Envoyer la demande **sans cocher** le consentement : message d'erreur (loi 09-08).
5. Cocher la case et envoyer : la demande apparaît dans **Mes demandes** avec l'état « En attente ».
6. Refaire une demande pour la même formation : elle est refusée (une seule demande active par formation).

### Étape 2 — Responsable : planifier (US05 à US07, US09 à US11, RM06)
1. Se connecter avec le compte du responsable.
2. **Planification > Planifier une session** : choisir la formation, Salma Bennani, des dates futures et 2 places.
3. Planifier une deuxième session aux mêmes dates pour Salma : refusée (un formateur ne peut pas avoir deux sessions qui se chevauchent).

### Étape 3 — Responsable : traiter les demandes (US14 à US17, RM02 à RM05)
1. Ouvrir **Demandes** : la demande d'Imane est « En attente ».
2. **Valider** : seules les sessions de la bonne formation, pas commencées et avec des places sont proposées. Choisir la session et inscrire la candidate.
3. Pour une autre demande, **Refuser** sans motif : refusé. Écrire un motif et confirmer.
4. **Planification > Sessions**, puis l'icône 👥 : la liste des inscrits avec le compteur inscrits / maximum.

### Étape 4 — Candidate : suivre ses demandes (US13)
1. Se reconnecter avec le compte de la candidate et ouvrir **Mes demandes** : « Validée » avec la session et la formatrice, « Refusée » avec le motif.

### Étape 5 — Formatrice (US18, US19)
1. Se connecter avec `formateur1@centre.ma` et ouvrir **Mes sessions**, puis **Voir le groupe**.
2. Se connecter avec `formateur2@centre.ma` et ouvrir la même adresse `/Formateur/Sessions/Participants/{id}` : **Accès refusé**.

### Étape 6 — Valeur ajoutée (Sprint 4)
1. Responsable, **Pilotage > Statistiques** : indicateurs (taux d'acceptation, délai moyen, remplissage) et graphiques.
2. **Pilotage > Journal d'audit** : la connexion échouée apparaît en alerte, la validation et le refus sont tracés avec l'utilisateur et la date.
3. **Demandes > Exporter (Excel)** et **Inscrits > Exporter (Excel)** : les fichiers s'ouvrent directement dans Excel.

## 3. Questions possibles du jury

| Question | Réponse courte |
|----------|----------------|
| Comment évitez-vous de dépasser le nombre de places ? | La capacité est revérifiée côté serveur dans une transaction sérialisable au moment de la validation (RM04). |
| Un candidat peut-il voir les demandes d'un autre ? | Non : l'identifiant vient du cookie de connexion, jamais de l'URL, et chaque dossier de pages est réservé à un rôle. |
| Où sont stockés les mots de passe ? | ASP.NET Core Identity les stocke hachés ; le compte est bloqué 10 minutes après 5 échecs. |
| Comment le travail a-t-il été organisé ? | Scrum sur GitHub : issues par user story, milestones par sprint, tableau Kanban, une branche et une Pull Request relue par un autre membre pour chaque story. |
