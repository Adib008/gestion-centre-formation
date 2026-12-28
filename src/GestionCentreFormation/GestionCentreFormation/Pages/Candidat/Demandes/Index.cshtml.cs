using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Candidat.Demandes
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<DemandeInscription> Demandes { get; set; } = new List<DemandeInscription>();

        public async Task<IActionResult> OnGetAsync()
        {
            // L'identifiant vient du cookie de connexion, jamais de l'URL :
            // un candidat ne peut donc pas lire les demandes d'un autre candidat
            var candidatId = _userManager.GetUserId(User);
            if (candidatId == null)
            {
                return Challenge();
            }

            Demandes = await _context.DemandesInscription
                .Where(d => d.CandidatId == candidatId)
                .Include(d => d.Formation)
                .Include(d => d.Inscription)
                    .ThenInclude(i => i!.Session)
                        .ThenInclude(s => s!.Formateur)
                .OrderByDescending(d => d.DateDemande)
                .AsNoTracking()
                .ToListAsync();

            return Page();
        }
    }
}
