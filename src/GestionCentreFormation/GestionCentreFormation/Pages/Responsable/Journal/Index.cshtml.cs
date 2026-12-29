using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Journal
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // On affiche au plus les 300 derniers événements
        public const int Limite = 300;

        public IList<EvenementAudit> Evenements { get; set; } = new List<EvenementAudit>();

        public IList<string> Categories { get; } = new List<string> { "Connexion", "Formation", "Session", "Demande", "Inscription" };

        [BindProperty(SupportsGet = true)]
        public string? Categorie { get; set; }

        // Recherche dans l'utilisateur et les détails
        [BindProperty(SupportsGet = true)]
        public string? Recherche { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool AlertesSeulement { get; set; }

        // Indicateurs de sécurité sur les dernières 24 heures
        public int EchecsConnexion24h { get; set; }
        public int ComptesBloques24h { get; set; }

        public async Task OnGetAsync()
        {
            var requete = _context.EvenementsAudit.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(Categorie))
            {
                requete = requete.Where(e => e.Categorie == Categorie);
            }

            if (!string.IsNullOrWhiteSpace(Recherche))
            {
                var texte = Recherche.Trim();
                requete = requete.Where(e => e.Utilisateur.Contains(texte) || (e.Details != null && e.Details.Contains(texte)));
            }

            if (AlertesSeulement)
            {
                requete = requete.Where(e => e.Alerte);
            }

            Evenements = await requete
                .OrderByDescending(e => e.DateHeure)
                .Take(Limite)
                .ToListAsync();

            var depuis = DateTime.Now.AddHours(-24);
            EchecsConnexion24h = await _context.EvenementsAudit
                .CountAsync(e => e.Categorie == "Connexion" && e.Action == "Échec" && e.DateHeure >= depuis);
            ComptesBloques24h = await _context.EvenementsAudit
                .CountAsync(e => e.Categorie == "Connexion" && e.Action == "Compte bloqué" && e.DateHeure >= depuis);
        }
    }
}
