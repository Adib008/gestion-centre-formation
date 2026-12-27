using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GestionCentreFormation.Models
{
    // Utilisateur de l'application : candidat, responsable ou formateur (selon son rôle)
    public class Utilisateur : IdentityUser
    {
        [Required, StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        // Renseignée uniquement pour les formateurs
        [StringLength(100)]
        [Display(Name = "Spécialité")]
        public string? Specialite { get; set; }

        [NotMapped]
        [Display(Name = "Nom complet")]
        public string NomComplet => $"{Prenom} {Nom}";

        // Sessions animées (formateur)
        public ICollection<Session> SessionsAnimees { get; set; } = new List<Session>();

        // Demandes soumises (candidat)
        public ICollection<DemandeInscription> Demandes { get; set; } = new List<DemandeInscription>();
    }
}
