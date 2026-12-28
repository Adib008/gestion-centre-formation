using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Formateur.Sessions
{
    public class ParticipantsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public ParticipantsModel(ApplicationDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Session Session { get; set; } = new();

        public IList<DemandeInscription> Participants { get; set; } = new List<DemandeInscription>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var session = await _context.Sessions
                .Include(s => s.Formation)
                .Include(s => s.Inscriptions)
                    .ThenInclude(i => i.DemandeInscription)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            // Contrôle d'accès : un formateur ne voit que le groupe de ses propres sessions.
            // Changer l'identifiant dans l'URL mène à la page « Accès refusé ».
            if (session.FormateurId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            Session = session;
            Participants = session.Inscriptions
                .Where(i => i.DemandeInscription != null)
                .Select(i => i.DemandeInscription!)
                .OrderBy(d => d.Nom)
                .ThenBy(d => d.Prenom)
                .ToList();

            return Page();
        }
    }
}
