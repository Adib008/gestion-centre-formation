# Diagramme de classes

```mermaid
classDiagram
    direction LR

    class IdentityUser {
        <<ASP.NET Core Identity>>
        +string Id
        +string Email
        +string PasswordHash
    }

    class Utilisateur {
        +string Nom
        +string Prenom
        +string? Specialite
        +string NomComplet()
    }

    class Formation {
        +int Id
        +string Code
        +string Intitule
        +string Description
        +int DureeHeures
        +decimal Tarif
    }

    class Session {
        +int Id
        +DateTime DateDebut
        +DateTime DateFin
        +int NombreMaxParticipants
        +int PlacesRestantes()
        +bool EstComplete()
        +bool EstCommencee()
    }

    class DemandeInscription {
        +int Id
        +string Nom
        +string Prenom
        +string Email
        +DateTime DateDemande
        +StatutDemande Statut
        +string? MotifRefus
        +DateTime? DateTraitement
        +bool ConsentementDonnees
    }

    class Inscription {
        +int Id
        +DateTime DateInscription
    }

    class StatutDemande {
        <<enumeration>>
        EnAttente
        Validee
        Refusee
    }

    class InscriptionService {
        <<service>>
        +SoumettreDemande(candidatId, formationId) Resultat
        +ValiderDemande(demandeId, sessionId) Resultat
        +RefuserDemande(demandeId, motif) Resultat
    }

    IdentityUser <|-- Utilisateur
    Formation "1" -- "0..*" Session : est planifiée en
    Utilisateur "1" -- "0..*" Session : anime (Formateur)
    Utilisateur "1" -- "0..*" DemandeInscription : soumet (Candidat)
    Formation "1" -- "0..*" DemandeInscription : concerne
    DemandeInscription "1" -- "0..1" Inscription : donne lieu à
    Session "1" -- "0..*" Inscription : contient
    DemandeInscription ..> StatutDemande
    InscriptionService ..> DemandeInscription
    InscriptionService ..> Session
    InscriptionService ..> Inscription
```

## Choix de conception

- **Un seul type d'utilisateur (`Utilisateur`) avec des rôles** (Candidat, Responsable, Formateur)
  plutôt que trois classes héritées : c'est la méthode standard d'ASP.NET Core Identity,
  et une personne pourrait avoir plusieurs rôles.
- **`DemandeInscription` et `Inscription` sont séparées** : le candidat demande une *formation*,
  le responsable l'inscrit dans une *session*. Une demande refusée n'a pas d'inscription.
- **Nom, prénom et email sont copiés dans la demande** comme le demande le cahier des charges
  (le candidat « renseigne » ces informations au moment de la demande).
- **Les règles métier sont dans `InscriptionService`** et pas dans les pages :
  elles sont réutilisables et testables.

## Modèle relationnel (tables générées par Entity Framework Core)

| Table | Clé primaire | Clés étrangères | Contraintes |
|-------|--------------|-----------------|-------------|
| AspNetUsers (Utilisateur) | Id | — | Email unique |
| Formations | Id | — | Code unique |
| Sessions | Id | FormationId, FormateurId | DateFin > DateDebut, NombreMaxParticipants > 0 |
| DemandesInscription | Id | CandidatId, FormationId | Statut, MotifRefus obligatoire si refusée |
| Inscriptions | Id | DemandeId (unique), SessionId | une inscription par demande |
