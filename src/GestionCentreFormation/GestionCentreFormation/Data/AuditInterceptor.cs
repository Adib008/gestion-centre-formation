using GestionCentreFormation.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GestionCentreFormation.Data
{
    // Ajoute automatiquement une ligne au journal d'audit à chaque enregistrement
    // d'une formation, d'une session, d'une demande ou d'une inscription.
    // Les pages n'ont rien à faire : aucun changement ne peut être oublié.
    public class AuditInterceptor : SaveChangesInterceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditInterceptor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context != null)
            {
                AjouterEvenements(eventData.Context);
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            if (eventData.Context != null)
            {
                AjouterEvenements(eventData.Context);
            }

            return base.SavingChanges(eventData, result);
        }

        private void AjouterEvenements(DbContext context)
        {
            context.ChangeTracker.DetectChanges();

            var httpContext = _httpContextAccessor.HttpContext;
            var utilisateur = httpContext?.User.Identity?.IsAuthenticated == true
                ? httpContext.User.Identity.Name ?? "inconnu"
                : "système";
            var adresseIp = httpContext?.Connection.RemoteIpAddress?.ToString();

            var evenements = new List<EvenementAudit>();

            foreach (var entree in context.ChangeTracker.Entries().ToList())
            {
                if (entree.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
                {
                    continue;
                }

                var evenement = Decrire(entree);
                if (evenement == null)
                {
                    continue;
                }

                evenement.Utilisateur = utilisateur;
                evenement.AdresseIp = adresseIp;
                if (evenement.Details?.Length > 500)
                {
                    evenement.Details = evenement.Details[..497] + "...";
                }
                evenements.Add(evenement);
            }

            if (evenements.Count > 0)
            {
                context.Set<EvenementAudit>().AddRange(evenements);
            }
        }

        // Transforme un changement en phrase lisible pour le responsable
        private static EvenementAudit? Decrire(EntityEntry entree)
        {
            var action = entree.State switch
            {
                EntityState.Added => "Création",
                EntityState.Modified => "Modification",
                _ => "Suppression"
            };

            switch (entree.Entity)
            {
                case Formation formation:
                    return new EvenementAudit
                    {
                        Categorie = "Formation",
                        Action = action,
                        Details = $"{formation.Code} - {formation.Intitule}{ChampsModifies(entree)}"
                    };

                case Session session:
                    return new EvenementAudit
                    {
                        Categorie = "Session",
                        Action = action,
                        Details = $"Formation n°{session.FormationId}, du {session.DateDebut:dd/MM/yyyy} au {session.DateFin:dd/MM/yyyy}, " +
                                  $"{session.NombreMaxParticipants} places{ChampsModifies(entree)}"
                    };

                case DemandeInscription demande:
                    if (entree.State == EntityState.Added)
                    {
                        return new EvenementAudit
                        {
                            Categorie = "Demande",
                            Action = "Envoi",
                            Details = $"{demande.Prenom} {demande.Nom} - formation n°{demande.FormationId}"
                        };
                    }

                    // Changement d'état : validation ou refus
                    var statut = entree.Property(nameof(DemandeInscription.Statut));
                    if (entree.State == EntityState.Modified && statut.IsModified)
                    {
                        return new EvenementAudit
                        {
                            Categorie = "Demande",
                            Action = demande.Statut == StatutDemande.Validee ? "Validation" : "Refus",
                            Details = $"{demande.Prenom} {demande.Nom} - formation n°{demande.FormationId}" +
                                      (demande.Statut == StatutDemande.Refusee ? $" - motif : {demande.MotifRefus}" : "")
                        };
                    }

                    return new EvenementAudit
                    {
                        Categorie = "Demande",
                        Action = action,
                        Details = $"{demande.Prenom} {demande.Nom}{ChampsModifies(entree)}"
                    };

                case Inscription inscription:
                    return new EvenementAudit
                    {
                        Categorie = "Inscription",
                        Action = action,
                        Details = $"Demande n°{inscription.DemandeInscriptionId} inscrite à la session n°{inscription.SessionId}"
                    };

                default:
                    // Les autres tables (comptes Identity, journal) ne sont pas journalisées ici
                    return null;
            }
        }

        // Pour une modification : « (champs : DateDebut, NombreMaxParticipants) »
        private static string ChampsModifies(EntityEntry entree)
        {
            if (entree.State != EntityState.Modified)
            {
                return string.Empty;
            }

            var champs = entree.Properties
                .Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
                .Select(p => p.Metadata.Name)
                .ToList();

            return champs.Count == 0 ? string.Empty : $" (champs : {string.Join(", ", champs)})";
        }
    }
}
