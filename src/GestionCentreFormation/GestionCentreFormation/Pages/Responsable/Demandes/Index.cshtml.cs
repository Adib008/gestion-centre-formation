using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Demandes
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<DemandeInscription> Demandes { get; set; } = new List<DemandeInscription>();

        public SelectList Formations { get; set; } = default!;

        public SelectList Etats { get; set; } = default!;

        // Par défaut on affiche les demandes à traiter ; valeur vide = tous les états
        [BindProperty(SupportsGet = true)]
        public StatutDemande? Statut { get; set; } = StatutDemande.EnAttente;

        [BindProperty(SupportsGet = true)]
        public int? FormationId { get; set; }

        public async Task OnGetAsync()
        {
            var formations = await _context.Formations
                .OrderBy(f => f.Intitule)
                .AsNoTracking()
                .ToListAsync();
            Formations = new SelectList(formations, "Id", "Intitule", FormationId);

            Etats = new SelectList(new[]
            {
                new { Valeur = StatutDemande.EnAttente, Libelle = "En attente" },
                new { Valeur = StatutDemande.Validee, Libelle = "Validée" },
                new { Valeur = StatutDemande.Refusee, Libelle = "Refusée" }
            }, "Valeur", "Libelle", Statut);

            var requete = _context.DemandesInscription
                .Include(d => d.Formation)
                .Include(d => d.Inscription)
                    .ThenInclude(i => i!.Session)
                .AsNoTracking()
                .AsQueryable();

            if (Statut.HasValue)
            {
                requete = requete.Where(d => d.Statut == Statut.Value);
            }

            if (FormationId.HasValue)
            {
                requete = requete.Where(d => d.FormationId == FormationId.Value);
            }

            // Les plus anciennes en premier : premier arrivé, premier traité
            Demandes = await requete.OrderBy(d => d.DateDemande).ToListAsync();
        }
    }
}
