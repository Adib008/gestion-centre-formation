# Diagramme de cas d'utilisation

```mermaid
flowchart LR
    Visiteur["👤 Visiteur"]
    Candidat["👤 Candidat"]
    Responsable["👤 Responsable du centre"]
    Formateur["👤 Formateur"]

    subgraph SYS["Système : Gestion du centre de formation"]
        direction TB
        UC0(["S'authentifier"])
        UC1(["Consulter le catalogue"])
        UC2(["Créer un compte"])
        UC3(["Soumettre une demande d'inscription"])
        UC4(["Consulter l'état de sa demande"])
        UC5(["Gérer les formations<br/>ajouter, modifier, consulter"])
        UC6(["Gérer les sessions<br/>créer, modifier, consulter"])
        UC7(["Traiter une demande"])
        UC7a(["Valider la demande"])
        UC7b(["Refuser la demande"])
        UC8(["Vérifier la capacité de la session"])
        UC9(["Consulter les inscriptions"])
        UC10(["Consulter les inscrits d'une session"])
        UC11(["Gérer les formateurs"])
        UC12(["Consulter ses sessions"])
        UC13(["Consulter les participants"])
    end

    Visiteur --- UC1
    Visiteur --- UC2
    Candidat --- UC3
    Candidat --- UC4
    Candidat --- UC1
    Responsable --- UC5
    Responsable --- UC6
    Responsable --- UC7
    Responsable --- UC9
    Responsable --- UC10
    Responsable --- UC11
    Formateur --- UC12
    Formateur --- UC13

    UC3 -. "«include»" .-> UC0
    UC7 -. "«include»" .-> UC0
    UC12 -. "«include»" .-> UC0
    UC7a -. "«extend»" .-> UC7
    UC7b -. "«extend»" .-> UC7
    UC7a -. "«include»" .-> UC8
```

Le Candidat hérite du Visiteur : un candidat connecté peut aussi consulter le catalogue.

## Fiches descriptives des cas principaux

### CU « Soumettre une demande d'inscription »

| Élément | Description |
|---------|-------------|
| Acteur | Candidat |
| Précondition | Le candidat est connecté |
| Postcondition | Une demande « En attente » est enregistrée |
| Scénario nominal | 1. Le candidat choisit une formation dans le catalogue<br/>2. Il clique sur « Demander une inscription »<br/>3. Le système affiche le formulaire prérempli (nom, prénom, email)<br/>4. Le candidat accepte le traitement de ses données et valide<br/>5. Le système vérifie qu'il n'a pas déjà une demande active pour cette formation<br/>6. Le système enregistre la demande avec l'état « En attente » |
| Scénario alternatif | 5a. Une demande active existe déjà : le système affiche un message et n'enregistre rien<br/>4a. Le consentement n'est pas coché : le système demande de le cocher |

### CU « Traiter une demande »

| Élément | Description |
|---------|-------------|
| Acteur | Responsable du centre |
| Précondition | Le responsable est connecté ; la demande est « En attente » |
| Postcondition | La demande est « Validée » (avec une inscription) ou « Refusée » (avec un motif) |
| Scénario nominal (validation) | 1. Le responsable ouvre la demande<br/>2. Le système affiche les sessions de la formation qui n'ont pas commencé et ont des places<br/>3. Le responsable choisit une session et valide<br/>4. Le système vérifie à nouveau la capacité dans une transaction<br/>5. Le système crée l'inscription et passe la demande à « Validée » |
| Scénario alternatif (refus) | 3a. Aucune session ne convient ou les conditions ne sont pas respectées : le responsable saisit un motif et refuse ; le système passe la demande à « Refusée » |
| Exception | 4a. La session est devenue complète entre-temps : le système annule l'opération et affiche un message |

### CU « Gérer les sessions »

| Élément | Description |
|---------|-------------|
| Acteur | Responsable du centre |
| Précondition | Le responsable est connecté ; au moins une formation et un formateur existent |
| Postcondition | La session est enregistrée |
| Scénario nominal | 1. Le responsable choisit la formation, les dates, le nombre maximal et le formateur<br/>2. Le système vérifie la cohérence (fin après début, nombre maximal > 0, formateur libre)<br/>3. Le système enregistre la session |
| Scénario alternatif | 2a. Une règle n'est pas respectée : le système affiche l'erreur à côté du champ concerné |
