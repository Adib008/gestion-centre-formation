using System.ComponentModel.DataAnnotations;
using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Demandes
{
    public class RefuserModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public RefuserModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public DemandeInscription Demande { get; set; } = new();

        // RM05 : un refus a toujours un motif
        [BindProperty]
        [Required(ErrorMessage = "Le motif du refus est obligatoire.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Le motif doit contenir entre 5 et 500 caractères.")]
        [Display(Name = "Motif du refus")]
        public string MotifRefus { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var demande = await _context.DemandesInscription
                .Include(d => d.Formation)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null)
            {
                return NotFound();
            }

            if (demande.Statut != StatutDemande.EnAttente)
            {
                TempData["Erreur"] = "Cette demande a déjà été traitée.";
                return RedirectToPage("./Index");
            }

            Demande = demande;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var demande = await _context.DemandesInscription
                .Include(d => d.Formation)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null)
            {
                return NotFound();
            }

            if (demande.Statut != StatutDemande.EnAttente)
            {
                TempData["Erreur"] = "Cette demande a déjà été traitée.";
                return RedirectToPage("./Index");
            }

            if (!ModelState.IsValid)
            {
                Demande = demande;
                return Page();
            }

            demande.Statut = StatutDemande.Refusee;
            demande.MotifRefus = MotifRefus.Trim();
            demande.DateTraitement = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Succes"] = $"La demande de {demande.Prenom} {demande.Nom} a été refusée.";
            return RedirectToPage("./Index");
        }
    }
}
