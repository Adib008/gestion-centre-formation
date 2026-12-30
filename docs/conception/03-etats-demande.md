# Diagramme d'états — Demande d'inscription

```mermaid
stateDiagram-v2
    [*] --> EnAttente : Le candidat soumet la demande

    EnAttente --> Validee : Le responsable valide<br/>[conditions respectées et place disponible]
    EnAttente --> Refusee : Le responsable refuse<br/>[motif saisi]

    Validee --> [*]
    Refusee --> [*]

    note right of EnAttente
        Le candidat ne peut pas soumettre
        une autre demande pour la même formation
    end note

    note right of Validee
        Une inscription est créée
        dans une session
    end note

    note right of Refusee
        Le motif est visible
        par le candidat
    end note
```

# Diagramme d'activité — Traiter une demande

```mermaid
flowchart TB
    A((Début)) --> B[Ouvrir une demande En attente]
    B --> C{Conditions d'inscription<br/>respectées ?}
    C -- Non --> R[Saisir le motif du refus]
    C -- Oui --> D{Session de la formation<br/>non commencée avec place ?}
    D -- Non --> R
    D -- Oui --> E[Choisir la session]
    E --> F{Place encore disponible ?<br/>vérification en transaction}
    F -- Non --> D
    F -- Oui --> G[Créer l'inscription<br/>Statut = Validée]
    R --> H[Statut = Refusée]
    G --> Z((Fin))
    H --> Z
```
