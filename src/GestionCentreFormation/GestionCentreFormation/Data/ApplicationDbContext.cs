using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Data
{
    public class ApplicationDbContext : IdentityDbContext<Utilisateur>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Formation> Formations => Set<Formation>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<DemandeInscription> DemandesInscription => Set<DemandeInscription>();
        public DbSet<Inscription> Inscriptions => Set<Inscription>();
        public DbSet<EvenementAudit> EvenementsAudit => Set<EvenementAudit>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Formation>(entity =>
            {
                entity.HasIndex(f => f.Code).IsUnique();
                entity.Property(f => f.Tarif).HasPrecision(10, 2);
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Formation_Duree", "[DureeHeures] > 0");
                    t.HasCheckConstraint("CK_Formation_Tarif", "[Tarif] > 0");
                });
            });

            builder.Entity<Session>(entity =>
            {
                // Restrict : on ne supprime pas une formation ou un formateur qui a des sessions
                entity.HasOne(s => s.Formation)
                      .WithMany(f => f.Sessions)
                      .HasForeignKey(s => s.FormationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Formateur)
                      .WithMany(u => u.SessionsAnimees)
                      .HasForeignKey(s => s.FormateurId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Session_Dates", "[DateFin] > [DateDebut]");
                    t.HasCheckConstraint("CK_Session_Capacite", "[NombreMaxParticipants] > 0");
                });
            });

            builder.Entity<DemandeInscription>(entity =>
            {
                entity.ToTable("DemandesInscription");

                entity.HasOne(d => d.Candidat)
                      .WithMany(u => u.Demandes)
                      .HasForeignKey(d => d.CandidatId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Formation)
                      .WithMany(f => f.Demandes)
                      .HasForeignKey(d => d.FormationId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Le statut est stocké en texte pour être lisible dans la base
                entity.Property(d => d.Statut)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                entity.HasIndex(d => new { d.CandidatId, d.FormationId, d.Statut });
            });

            // Journal d'audit : index sur la date pour afficher les derniers événements rapidement
            builder.Entity<EvenementAudit>(entity =>
            {
                entity.ToTable("JournalAudit");
                entity.HasIndex(e => e.DateHeure);
            });

            builder.Entity<Inscription>(entity =>
            {
                // Une demande donne au maximum une inscription
                entity.HasIndex(i => i.DemandeInscriptionId).IsUnique();

                entity.HasOne(i => i.DemandeInscription)
                      .WithOne(d => d.Inscription)
                      .HasForeignKey<Inscription>(i => i.DemandeInscriptionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Session)
                      .WithMany(s => s.Inscriptions)
                      .HasForeignKey(i => i.SessionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
