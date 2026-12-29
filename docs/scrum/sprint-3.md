# Sprint 3 — Traitement des demandes et espace formateur

## Sprint Planning
- **Date de début :** 28/12/2026
- **Date de fin :** 29/12/2026
- **Product Owner :** Adib
- **Scrum Master :** Kenza
- **Objectif du sprint :** le responsable valide ou refuse les demandes, et le formateur consulte ses sessions et son groupe.

| Story | Responsable | Points |
|-------|-------------|--------|
| US14 — Consulter les demandes | Kenza | 3 |
| US15 — Valider une demande | Adib | 8 |
| US16 — Refuser une demande avec motif | Kenza | 3 |
| US17 — Voir les inscrits d'une session | Kenza | 2 |
| US18 — Formateur : consulter mes sessions | Aya | 2 |
| US19 — Formateur : voir les participants | Aya | 2 |
| **Total** | | **20** |

## Sprint Review
- **Date :** 29/12/2026
- **Stories terminées :**
  - US15 — Pull Request #33 : validation d'une demande. Seules les sessions de la formation demandée (RM02), pas commencées (RM03) et avec des places sont proposées. Le nombre de places est revérifié dans une transaction sérialisable (RM04) et un candidat ne peut pas être inscrit deux fois à la même session.
  - US18 et US19 — Pull Request #32 : espace formateur. Un formateur qui ouvre le groupe d'un autre formateur par l'URL arrive sur « Accès refusé ».
- **Stories non terminées (retour au backlog) :**
  - US14, US16 et US17 (Kenza) : code terminé et testé en local, Pull Request en attente du compte GitHub de Kenza
- **Remarques après la démonstration :**
  - Toutes les règles métier RM01 à RM07 sont maintenant appliquées côté serveur.
  - Le menu du responsable passe sur deux lignes sur un petit écran : à corriger au Sprint 4.

### Tests de la démonstration
| Test | Résultat |
|------|----------|
| Valider une demande sans session disponible | ✅ message avec les liens « Planifier » et « Refuser » |
| Valider une demande avec une session (WEB-101) | ✅ demande « Validée », compteur 1 / 2 |
| Refuser sans motif (RM05) | ✅ refusé |
| Refuser avec un motif | ✅ le candidat voit le motif |
| Liste des inscrits d'une session | ✅ |
| Le formateur voit ses sessions et son groupe | ✅ |
| Un autre formateur ouvre ce groupe par l'URL | ✅ Accès refusé |
| Un candidat ouvre une page du responsable | ✅ Accès refusé |

## Rétrospective
| À garder | À améliorer | Actions pour le prochain sprint |
|----------|-------------|---------------------------------|
| Tests de sécurité en changeant l'identifiant dans l'URL | Le menu du responsable devient trop long | Regrouper les liens dans des menus déroulants (US20) |
| Transaction pour les règles de capacité | Les données de test se perdent quand on change de machine | Décrire les comptes et le scénario de test dans un guide de démonstration |
| Pull Request liée à son issue (« Closes #n ») | | |
