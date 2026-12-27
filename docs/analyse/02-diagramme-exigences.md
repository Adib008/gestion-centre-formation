# Diagramme d'exigences

Les exigences sont tirées du cahier des charges.
EF = exigence fonctionnelle, ENF = exigence non fonctionnelle.

```mermaid
requirementDiagram

requirement gestion_centre {
    id: R0
    text: "Informatiser la gestion des formations, inscriptions et sessions"
    risk: high
    verifymethod: demonstration
}

functionalRequirement gerer_formations {
    id: EF1
    text: "Le responsable ajoute, modifie et consulte les formations"
    risk: low
    verifymethod: test
}

functionalRequirement consulter_catalogue {
    id: EF2
    text: "Le candidat consulte les formations proposees"
    risk: low
    verifymethod: test
}

functionalRequirement soumettre_demande {
    id: EF3
    text: "Le candidat soumet une demande avec nom, prenom, email et formation"
    risk: medium
    verifymethod: test
}

functionalRequirement traiter_demande {
    id: EF4
    text: "Le responsable valide ou refuse la demande avec un motif"
    risk: high
    verifymethod: test
}

functionalRequirement suivre_demandes {
    id: EF5
    text: "Le responsable suit les inscriptions, le candidat suit sa demande"
    risk: medium
    verifymethod: test
}

functionalRequirement gerer_sessions {
    id: EF6
    text: "Le responsable cree, modifie et consulte les sessions et leurs inscrits"
    risk: medium
    verifymethod: test
}

functionalRequirement espace_formateur {
    id: EF7
    text: "Le formateur consulte ses sessions et leurs participants"
    risk: low
    verifymethod: test
}

performanceRequirement controle_capacite {
    id: ENF1
    text: "Aucune session ne depasse son nombre maximal de participants"
    risk: high
    verifymethod: test
}

designConstraint acces_par_role {
    id: ENF2
    text: "Les fonctionnalites dependent du role : candidat, responsable, formateur"
    risk: medium
    verifymethod: inspection
}

designConstraint coherence_donnees {
    id: ENF3
    text: "Le systeme assure la coherence des informations enregistrees"
    risk: medium
    verifymethod: test
}

designConstraint protection_donnees {
    id: ENF4
    text: "Le systeme protege les donnees personnelles des candidats"
    risk: high
    verifymethod: inspection
}

interfaceRequirement interface_web {
    id: ENF5
    text: "Application accessible depuis un navigateur, simple a utiliser"
    risk: low
    verifymethod: demonstration
}

element app {
    type: "ASP.NET Core Razor Pages"
}

element identity {
    type: "ASP.NET Core Identity"
}

element service_inscription {
    type: "Service InscriptionService"
}

gestion_centre - contains -> gerer_formations
gestion_centre - contains -> consulter_catalogue
gestion_centre - contains -> soumettre_demande
gestion_centre - contains -> traiter_demande
gestion_centre - contains -> suivre_demandes
gestion_centre - contains -> gerer_sessions
gestion_centre - contains -> espace_formateur
gestion_centre - contains -> acces_par_role
gestion_centre - contains -> coherence_donnees
gestion_centre - contains -> protection_donnees
gestion_centre - contains -> interface_web
traiter_demande - derives -> controle_capacite
app - satisfies -> interface_web
identity - satisfies -> acces_par_role
identity - satisfies -> protection_donnees
service_inscription - satisfies -> controle_capacite
service_inscription - satisfies -> traiter_demande
```

## Tableau de traçabilité

| Exigence | User Stories |
|----------|--------------|
| EF1 Gérer les formations | US05, US06, US07 |
| EF2 Consulter le catalogue | US08 |
| EF3 Soumettre une demande | US12 |
| EF4 Traiter une demande | US15, US16 |
| EF5 Suivre les demandes | US13, US14 |
| EF6 Gérer les sessions | US09, US10, US11, US17 |
| EF7 Espace formateur | US18, US19 |
| ENF1 Contrôle de la capacité | US15 (RM04) |
| ENF2 Accès par rôle | US01, US02, US03, US04 |
| ENF3 Cohérence des données | RM01 à RM06, validations de chaque formulaire |
| ENF4 Protection des données | US03, US13, RM07 (consentement) |
| ENF5 Interface web | Toutes les pages (Bootstrap, responsive) |
