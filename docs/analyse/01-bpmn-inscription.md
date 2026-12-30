# Processus métier (BPMN) — Inscription à une formation

Ce diagramme décrit le processus d'inscription du cahier des charges,
avec un couloir (lane) par participant.

```mermaid
flowchart LR
    subgraph C["Candidat"]
        direction TB
        S((Début)) --> C1[Consulter le catalogue]
        C1 --> C2[Choisir une formation]
        C2 --> C3[Remplir la demande<br/>nom, prénom, email, formation]
        C9[Consulter l'état<br/>de sa demande] --> E((Fin))
    end

    subgraph SY["Système"]
        direction TB
        Y1[Enregistrer la demande<br/>état : En attente]
        Y2[Enregistrer l'inscription<br/>état : Validée]
        Y3[Enregistrer le refus et le motif<br/>état : Refusée]
    end

    subgraph R["Responsable du centre"]
        direction TB
        R1[Examiner la demande]
        R1 --> G1{Conditions<br/>respectées ?}
        G1 -- Oui --> R2[Chercher une session<br/>de la formation]
        R2 --> G2{Place<br/>disponible ?}
        G2 -- Oui --> R3[Valider et affecter<br/>à la session]
        G1 -- Non --> R4[Refuser avec un motif]
        G2 -- Non --> R4
    end

    C3 --> Y1 --> R1
    R3 --> Y2 --> C9
    R4 --> Y3 --> C9
```

## Processus de planification (Responsable / Formateur)

```mermaid
flowchart LR
    subgraph R["Responsable du centre"]
        direction TB
        S((Début)) --> R1[Créer une session<br/>dates, nombre maximal, formateur]
        R1 --> G{Données cohérentes ?<br/>dates, formateur libre}
        G -- Non --> R1
        G -- Oui --> R2[Consulter les sessions<br/>et la liste des inscrits]
    end

    subgraph F["Formateur"]
        direction TB
        F1[Consulter ses sessions] --> F2[Consulter la liste<br/>des participants] --> E((Fin))
    end

    R2 --> F1
```
