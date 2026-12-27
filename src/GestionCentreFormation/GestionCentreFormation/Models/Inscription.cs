using System.ComponentModel.DataAnnotations;

namespace GestionCentreFormation.Models
{
    // Inscription d'un candidat dans une session, créée quand une demande est validée
    public class Inscription
    {
        public int Id { get; set; }

        public int DemandeInscriptionId { get; set; }
        public DemandeInscription? DemandeInscription { get; set; }

        public int SessionId { get; set; }
        public Session? Session { get; set; }

        [Display(Name = "Date d'inscription")]
        public DateTime DateInscription { get; set; } = DateTime.Now;
    }
}
