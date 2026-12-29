using System.ComponentModel.DataAnnotations;

namespace GestionCentreFormation.Models
{
    // Une ligne du journal d'audit : qui a fait quoi, et quand
    public class EvenementAudit
    {
        public int Id { get; set; }

        [Display(Name = "Date")]
        public DateTime DateHeure { get; set; } = DateTime.Now;

        // Email de l'utilisateur connecté, ou « système » pour les traitements automatiques
        [Required, StringLength(256)]
        [Display(Name = "Utilisateur")]
        public string Utilisateur { get; set; } = string.Empty;

        // Connexion, Formation, Session, Demande, Inscription
        [Required, StringLength(30)]
        [Display(Name = "Catégorie")]
        public string Categorie { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string Action { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Détails")]
        public string? Details { get; set; }

        [StringLength(45)]
        [Display(Name = "Adresse IP")]
        public string? AdresseIp { get; set; }

        // Vrai pour les événements à surveiller (échec de connexion, compte bloqué)
        public bool Alerte { get; set; }
    }
}
