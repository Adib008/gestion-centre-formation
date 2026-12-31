using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Formations
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Formation Formation { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var formation = await _context.Formations
                .Include(f => f.Sessions)
                    .ThenInclude(s => s.Formateur)
                .Include(f => f.Sessions)
                    .ThenInclude(s => s.Inscriptions)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (formation == null)
            {
                return NotFound();
            }

            Formation = formation;
            return Page();
        }
    }
}
