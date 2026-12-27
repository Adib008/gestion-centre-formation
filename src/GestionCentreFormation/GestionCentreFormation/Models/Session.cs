using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionCentreFormation.Models
{
    public class Session : IValidatableObject
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez une formation.")]
        [Display(Name = "Formation")]
        public int FormationId { get; set; }
        public Formation? Formation { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DateFin { get; set; }

        [Range(1, 500, ErrorMessage = "Le nombre maximal doit être compris entre 1 et 500.")]
        [Display(Name = "Nombre maximal de participants")]
        public int NombreMaxParticipants { get; set; }

        [Required(ErrorMessage = "Choisissez un formateur.")]
        [Display(Name = "Formateur")]
        public string FormateurId { get; set; } = string.Empty;
        public Utilisateur? Formateur { get; set; }

        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        // Les inscriptions doivent être chargées (Include) pour que ces calculs soient justes
        [NotMapped]
        public int PlacesRestantes => NombreMaxParticipants - Inscriptions.Count;

        [NotMapped]
        public bool EstComplete => PlacesRestantes <= 0;

        [NotMapped]
        public bool EstCommencee => DateDebut.Date <= DateTime.Today;

        // Règle de cohérence : la date de fin est après la date de début
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateFin <= DateDebut)
            {
                yield return new ValidationResult(
                    "La date de fin doit être après la date de début.",
                    new[] { nameof(DateFin) });
            }
        }
    }
}
