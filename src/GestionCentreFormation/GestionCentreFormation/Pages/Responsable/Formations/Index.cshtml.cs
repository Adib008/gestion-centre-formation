using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Formations
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Formation> Formations { get; set; } = new List<Formation>();

        public async Task OnGetAsync()
        {
            Formations = await _context.Formations
                .Include(f => f.Sessions)
                .OrderBy(f => f.Code)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
