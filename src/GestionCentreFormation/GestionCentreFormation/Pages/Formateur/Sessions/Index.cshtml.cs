using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Formateur.Sessions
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

        public IList<Session> Sessions { get; set; } = new List<Session>();

        public async Task<IActionResult> OnGetAsync()
        {
            // Le formateur est identifié par son cookie de connexion : il ne voit que ses sessions
            var formateurId = _userManager.GetUserId(User);
            if (formateurId == null)
            {
                return Challenge();
            }

            Sessions = await _context.Sessions
                .Where(s => s.FormateurId == formateurId)
                .Include(s => s.Formation)
                .Include(s => s.Inscriptions)
                .OrderBy(s => s.DateDebut)
                .AsNoTracking()
                .ToListAsync();

            return Page();
        }
    }
}
