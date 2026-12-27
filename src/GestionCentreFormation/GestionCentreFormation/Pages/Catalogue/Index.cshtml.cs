using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Catalogue
{
    // Page publique : accessible sans connexion
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Formation> Formations { get; set; } = new List<Formation>();

        [BindProperty(SupportsGet = true)]
        public string? Recherche { get; set; }

        public async Task OnGetAsync()
        {
            var requete = _context.Formations.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(Recherche))
            {
                var texte = Recherche.Trim();
                requete = requete.Where(f => f.Intitule.Contains(texte)
                                          || f.Code.Contains(texte)
                                          || f.Description.Contains(texte));
            }

            Formations = await requete.OrderBy(f => f.Intitule).ToListAsync();
        }
    }
}
