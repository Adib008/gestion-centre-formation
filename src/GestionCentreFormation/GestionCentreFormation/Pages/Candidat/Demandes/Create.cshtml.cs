using System.ComponentModel.DataAnnotations;
using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Candidat.Demandes
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public DemandeInput Input { get; set; } = new();

        public SelectList Formations { get; set; } = default!;

        public class DemandeInput
        {
            [Range(1, int.MaxValue, ErrorMessage = "Choisissez une formation.")]
            [Display(Name = "Formation")]
            public int FormationId { get; set; }

            [Required(ErrorMessage = "Le nom est obligatoire.")]
            [StringLength(50)]
            public string Nom { get; set; } = string.Empty;

            [Required(ErrorMessage = "Le prénom est obligatoire.")]
            [StringLength(50)]
            [Display(Name = "Prénom")]
            public string Prenom { get; set; } = string.Empty;

            [Required(ErrorMessage = "L'adresse électronique est obligatoire.")]
            [EmailAddress(ErrorMessage = "L'adresse électronique n'est pas valide.")]
            [StringLength(256)]
            [Display(Name = "Adresse électronique")]
            public string Email { get; set; } = string.Empty;

            // RM07 : le consentement est obligatoire (loi 09-08)
            [Display(Name = "J'accepte le traitement de mes données personnelles pour cette demande")]
            public bool ConsentementDonnees { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int? formationId)
        {
            var candidat = await _userManager.GetUserAsync(User);
            if (candidat == null)
            {
                return Challenge();
            }

            // Informations préremplies depuis le compte du candidat
            Input.Nom = candidat.Nom;
            Input.Prenom = candidat.Prenom;
            Input.Email = candidat.Email ?? string.Empty;
            Input.FormationId = formationId ?? 0;

            await ChargerFormationsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var candidat = await _userManager.GetUserAsync(User);
            if (candidat == null)
            {
                return Challenge();
            }

            if (!Input.ConsentementDonnees)
            {
                ModelState.AddModelError("Input.ConsentementDonnees",
                    "Vous devez accepter le traitement de vos données pour envoyer la demande.");
            }

            var formation = await _context.Formations.FindAsync(Input.FormationId);
            if (formation == null)
            {
                ModelState.AddModelError("Input.FormationId", "La formation choisie n'existe pas.");
            }

            // RM01 : pas deux demandes actives (en attente ou validée) pour la même formation
            var demandeActive = await _context.DemandesInscription.AnyAsync(d =>
                d.CandidatId == candidat.Id
                && d.FormationId == Input.FormationId
                && (d.Statut == StatutDemande.EnAttente || d.Statut == StatutDemande.Validee));

            if (demandeActive)
            {
                ModelState.AddModelError("Input.FormationId",
                    "Vous avez déjà une demande en attente ou validée pour cette formation.");
            }

            if (!ModelState.IsValid)
            {
                await ChargerFormationsAsync();
                return Page();
            }

            var demande = new DemandeInscription
            {
                CandidatId = candidat.Id,
                FormationId = Input.FormationId,
                Nom = Input.Nom.Trim(),
                Prenom = Input.Prenom.Trim(),
                Email = Input.Email.Trim(),
                ConsentementDonnees = true,
                DateDemande = DateTime.Now,
                Statut = StatutDemande.EnAttente
            };

            _context.DemandesInscription.Add(demande);
            await _context.SaveChangesAsync();

            TempData["Succes"] = $"Votre demande pour « {formation!.Intitule} » a été envoyée. Elle est en attente de traitement.";
            return RedirectToPage("./Index");
        }

        private async Task ChargerFormationsAsync()
        {
            var formations = await _context.Formations
                .OrderBy(f => f.Intitule)
                .AsNoTracking()
                .ToListAsync();
            Formations = new SelectList(formations, "Id", "Intitule");
        }
    }
}
