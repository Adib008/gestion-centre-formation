# Sprint 2 — Sessions et demandes

## Sprint Planning
- **Date de début :** 27/12/2026
- **Date de fin :** 28/12/2026
- **Product Owner :** Aya
- **Scrum Master :** Adib
- **Objectif du sprint :** le responsable planifie les sessions et le candidat envoie et suit ses demandes d'inscription.

| Story | Responsable | Points |
|-------|-------------|--------|
| US09 — Créer une session | Adib | 5 |
| US10 — Modifier une session | Adib | 3 |
| US11 — Consulter les sessions planifiées | Kenza | 2 |
| US12 — Soumettre une demande d'inscription | Kenza | 5 |
| US13 — Suivre l'état de mes demandes | Aya | 3 |
| **Total** | | **18** |

## Sprint Review
- **Date :** 28/12/2026
- **Stories terminées :**
  - US09 et US10 — Pull Request #30 : planification et modification des sessions, avec les règles RM03 (session pas commencée), RM04 (maximum ≥ inscrits) et RM06 (pas de chevauchement pour un formateur)
  - US13 — Pull Request #31 : « Mes demandes », le candidat ne voit que ses propres demandes
- **Stories non terminées (retour au backlog) :**
  - US11 et US12 (Kenza) : code terminé et testé en local, Pull Request en attente du compte GitHub de Kenza (double authentification)
- **Remarques après la démonstration :**
  - Chevauchement d'un formateur : le message indique la session qui pose problème, c'est plus clair pour le responsable.
  - Une session déjà commencée ne peut plus être modifiée.

### Tests de la démonstration
| Test | Résultat |
|------|----------|
| Créer une session valide (Salma Bennani, 10/01 → 15/01/2027) | ✅ |
| Créer une session qui chevauche la précédente pour la même formatrice | ✅ refusée avec message |
| Date de début dans le passé | ✅ refusée |
| Modifier le nombre maximal de participants | ✅ |
| Demande sans consentement (RM07) | ✅ refusée |
| Deuxième demande active pour la même formation (RM01) | ✅ refusée |

## Rétrospective
| À garder | À améliorer | Actions pour le prochain sprint |
|----------|-------------|---------------------------------|
| Tester chaque story en local avant le push | Deux branches qui modifient le même menu (`_Layout.cshtml`) créent des conflits | Créer la deuxième branche à partir de la première quand elles touchent le même fichier |
| Une règle métier = un message d'erreur clair | Le compte de Kenza est bloqué par la double authentification | Régler la double authentification de Kenza avant le Sprint 3 |
| Relecture croisée de chaque Pull Request | | |
