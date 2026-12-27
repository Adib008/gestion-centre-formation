using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Catalogue
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Formation Formation { get; set; } = new();

        // Prochaines sessions affichées à titre d'information
        public IList<Session> ProchainesSessions { get; set; } = new List<Session>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var formation = await _context.Formations.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
            if (formation == null)
            {
                return NotFound();
            }

            Formation = formation;
            ProchainesSessions = await _context.Sessions
                .Where(s => s.FormationId == id && s.DateDebut > DateTime.Today)
                .Include(s => s.Inscriptions)
                .OrderBy(s => s.DateDebut)
                .AsNoTracking()
                .ToListAsync();

            return Page();
        }
    }
}
