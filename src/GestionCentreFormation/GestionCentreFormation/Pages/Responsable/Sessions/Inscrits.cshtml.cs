using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Sessions
{
    public class InscritsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public InscritsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Session Session { get; set; } = new();

        public IList<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var session = await _context.Sessions
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .Include(s => s.Inscriptions)
                    .ThenInclude(i => i.DemandeInscription)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            Session = session;
            Inscriptions = session.Inscriptions
                .OrderBy(i => i.DemandeInscription?.Nom)
                .ThenBy(i => i.DemandeInscription?.Prenom)
                .ToList();

            return Page();
        }
    }
}
