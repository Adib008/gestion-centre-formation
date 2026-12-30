using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using GestionCentreFormation.Services;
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

            Demandes = await ChargerDemandesAsync();
        }

        // Export CSV des demandes, avec les mêmes filtres que l'écran
        public async Task<IActionResult> OnGetExportAsync()
        {
            var demandes = await ChargerDemandesAsync();

            var contenu = ExportCsv.Generer(
                new[] { "Nom", "Prénom", "Adresse électronique", "Formation", "Date de la demande", "État", "Session", "Motif du refus", "Date de traitement" },
                demandes.Select(d => new string?[]
                {
                    d.Nom,
                    d.Prenom,
                    d.Email,
                    d.Formation?.Intitule,
                    d.DateDemande.ToString("dd/MM/yyyy HH:mm"),
                    d.Statut switch
                    {
                        StatutDemande.EnAttente => "En attente",
                        StatutDemande.Validee => "Validée",
                        _ => "Refusée"
                    },
                    d.Inscription?.Session == null
                        ? null
                        : $"{d.Inscription.Session.DateDebut:dd/MM/yyyy} - {d.Inscription.Session.DateFin:dd/MM/yyyy}",
                    d.MotifRefus,
                    d.DateTraitement?.ToString("dd/MM/yyyy HH:mm")
                }));

            return File(contenu, "text/csv", ExportCsv.NomFichier("demandes"));
        }

        // Requête commune à l'écran et à l'export
        private async Task<List<DemandeInscription>> ChargerDemandesAsync()
        {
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
            return await requete.OrderBy(d => d.DateDemande).ToListAsync();
        }
    }
}
