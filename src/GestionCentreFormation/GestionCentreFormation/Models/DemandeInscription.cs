using System.ComponentModel.DataAnnotations;

namespace GestionCentreFormation.Models
{
    public enum StatutDemande
    {
        [Display(Name = "En attente")]
        EnAttente,

        [Display(Name = "Validée")]
        Validee,

        [Display(Name = "Refusée")]
        Refusee
    }

    public class DemandeInscription
    {
        public int Id { get; set; }

        // Compte du candidat qui a soumis la demande
        public string CandidatId { get; set; } = string.Empty;
        public Utilisateur? Candidat { get; set; }

        [Display(Name = "Formation")]
        public int FormationId { get; set; }
        public Formation? Formation { get; set; }

        // Informations renseignées par le candidat au moment de la demande (cahier des charges)
        [Required, StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        [Display(Name = "Adresse électronique")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Date de la demande")]
        public DateTime DateDemande { get; set; } = DateTime.Now;

        [Display(Name = "État")]
        public StatutDemande Statut { get; set; } = StatutDemande.EnAttente;

        [StringLength(500)]
        [Display(Name = "Motif du refus")]
        public string? MotifRefus { get; set; }

        [Display(Name = "Date de traitement")]
        public DateTime? DateTraitement { get; set; }

        // Consentement au traitement des données personnelles (loi 09-08)
        public bool ConsentementDonnees { get; set; }

        // Inscription créée si la demande est validée
        public Inscription? Inscription { get; set; }
    }
}
