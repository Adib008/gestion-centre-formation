using System.ComponentModel.DataAnnotations;

namespace GestionCentreFormation.Models
{
    public class Formation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est obligatoire.")]
        [StringLength(20, ErrorMessage = "Le code ne doit pas dépasser 20 caractères.")]
        [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Le code contient seulement des lettres, des chiffres et des tirets.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'intitulé est obligatoire.")]
        [StringLength(150)]
        [Display(Name = "Intitulé")]
        public string Intitule { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est obligatoire.")]
        [StringLength(2000)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 2000, ErrorMessage = "La durée doit être comprise entre 1 et 2000 heures.")]
        [Display(Name = "Durée (heures)")]
        public int DureeHeures { get; set; }

        [Range(typeof(decimal), "1", "1000000", ErrorMessage = "Le tarif doit être compris entre 1 et 1 000 000 MAD.")]
        [Display(Name = "Tarif (MAD)")]
        [DisplayFormat(DataFormatString = "{0:N2} MAD")]
        public decimal Tarif { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();

        public ICollection<DemandeInscription> Demandes { get; set; } = new List<DemandeInscription>();
    }
}
