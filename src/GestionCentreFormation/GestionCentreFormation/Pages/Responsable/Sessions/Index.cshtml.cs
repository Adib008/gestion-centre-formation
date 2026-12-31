using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Sessions
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Session> Sessions { get; set; } = new List<Session>();

        public SelectList Formations { get; set; } = default!;

        // Filtre par formation (vide = toutes les formations)
        [BindProperty(SupportsGet = true)]
        public int? FormationId { get; set; }

        // Par défaut on cache les sessions terminées
        [BindProperty(SupportsGet = true)]
        public bool AfficherTerminees { get; set; }

        public async Task OnGetAsync()
        {
            var formations = await _context.Formations
                .OrderBy(f => f.Intitule)
                .AsNoTracking()
                .ToListAsync();
            Formations = new SelectList(formations, "Id", "Intitule", FormationId);

            var requete = _context.Sessions
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .Include(s => s.Inscriptions)
                .AsNoTracking()
                .AsQueryable();

            if (FormationId.HasValue)
            {
                requete = requete.Where(s => s.FormationId == FormationId.Value);
            }

            if (!AfficherTerminees)
            {
                requete = requete.Where(s => s.DateFin >= DateTime.Today);
            }

            Sessions = await requete.OrderBy(s => s.DateDebut).ToListAsync();
        }
    }
}
