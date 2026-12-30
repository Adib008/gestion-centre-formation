# Diagramme de séquence — Valider une demande d'inscription

```mermaid
sequenceDiagram
    autonumber
    actor R as Responsable
    participant P as Page TraiterDemande
    participant S as InscriptionService
    participant DB as Base de données

    R->>P: Ouvrir la demande
    P->>DB: Charger la demande et les sessions de la formation
    DB-->>P: Demande + sessions non commencées avec places
    P-->>R: Afficher la demande et les sessions proposées

    R->>P: Choisir une session et valider
    P->>S: ValiderDemande(demandeId, sessionId)
    S->>DB: Début de transaction

    S->>DB: Charger la demande et la session
    alt Demande pas « En attente »
        S-->>P: Erreur « demande déjà traitée »
    else Session d'une autre formation ou déjà commencée
        S-->>P: Erreur « session invalide »
    else Session complète (inscrits = maximum)
        S->>DB: Annuler la transaction
        S-->>P: Erreur « plus de place disponible »
    else Conditions respectées
        S->>DB: Créer l'inscription
        S->>DB: Statut = Validée, DateTraitement = maintenant
        S->>DB: Valider la transaction
        S-->>P: Succès
    end

    P-->>R: Message de résultat
```

# Diagramme de séquence — Soumettre une demande

```mermaid
sequenceDiagram
    autonumber
    actor C as Candidat
    participant P as Page NouvelleDemande
    participant S as InscriptionService
    participant DB as Base de données

    C->>P: Demander une inscription (formation)
    P->>DB: Charger le profil du candidat
    P-->>C: Formulaire prérempli
    C->>P: Confirmer + consentement
    P->>S: SoumettreDemande(candidatId, formationId)
    S->>DB: Existe-t-il une demande active pour cette formation ?
    alt Oui
        S-->>P: Erreur « demande déjà en cours »
    else Non
        S->>DB: Enregistrer la demande (En attente)
        S-->>P: Succès
    end
    P-->>C: Message de résultat
```
