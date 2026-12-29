using System.Globalization;
using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Statistiques
{
    // Tableau de bord d'aide à la décision : indicateurs calculés à partir des demandes et des sessions
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indicateurs clés
        public int TotalDemandes { get; set; }
        public int DemandesEnAttente { get; set; }
        public double? TauxAcceptation { get; set; }       // validées / traitées, en %
        public double? DelaiMoyenJours { get; set; }       // entre la demande et son traitement
        public double? TauxRemplissageMoyen { get; set; }  // sessions à venir, en %

        // Données des graphiques (envoyées en JSON à Chart.js)
        public int[] RepartitionEtats { get; set; } = new int[3];
        public List<string> FormationsLibelles { get; set; } = new();
        public List<int> FormationsEnAttente { get; set; } = new();
        public List<int> FormationsValidees { get; set; } = new();
        public List<int> FormationsRefusees { get; set; } = new();
        public List<string> SessionsLibelles { get; set; } = new();
        public List<double> SessionsRemplissage { get; set; } = new();
        public List<string> MoisLibelles { get; set; } = new();
        public List<int> MoisDemandes { get; set; } = new();

        // Délai lisible : en heures s'il est inférieur à un jour
        public string DelaiAffiche => DelaiMoyenJours switch
        {
            null => "—",
            < 1 / 24.0 => "< 1 h",
            < 1 => $"{DelaiMoyenJours.Value * 24:0} h",
            _ => $"{DelaiMoyenJours.Value:0.0} j"
        };

        // Formation la plus demandée (pour la phrase de synthèse)
        public string? FormationPlusDemandee { get; set; }

        public async Task OnGetAsync()
        {
            var demandes = await _context.DemandesInscription
                .Include(d => d.Formation)
                .AsNoTracking()
                .ToListAsync();

            var sessionsAVenir = await _context.Sessions
                .Where(s => s.DateDebut > DateTime.Today)
                .Include(s => s.Formation)
                .Include(s => s.Inscriptions)
                .OrderBy(s => s.DateDebut)
                .AsNoTracking()
                .ToListAsync();

            // Indicateurs clés
            TotalDemandes = demandes.Count;
            DemandesEnAttente = demandes.Count(d => d.Statut == StatutDemande.EnAttente);

            var traitees = demandes.Where(d => d.Statut != StatutDemande.EnAttente).ToList();
            if (traitees.Count > 0)
            {
                TauxAcceptation = 100.0 * traitees.Count(d => d.Statut == StatutDemande.Validee) / traitees.Count;

                var delais = traitees
                    .Where(d => d.DateTraitement.HasValue)
                    .Select(d => (d.DateTraitement!.Value - d.DateDemande).TotalDays)
                    .ToList();
                if (delais.Count > 0)
                {
                    DelaiMoyenJours = delais.Average();
                }
            }

            if (sessionsAVenir.Count > 0)
            {
                TauxRemplissageMoyen = sessionsAVenir.Average(s => 100.0 * s.Inscriptions.Count / s.NombreMaxParticipants);
            }

            // Graphique 1 : répartition des demandes par état
            RepartitionEtats = new[]
            {
                DemandesEnAttente,
                demandes.Count(d => d.Statut == StatutDemande.Validee),
                demandes.Count(d => d.Statut == StatutDemande.Refusee)
            };

            // Graphique 2 : demandes par formation et par état
            var parFormation = demandes
                .GroupBy(d => d.Formation?.Code ?? "?")
                .OrderByDescending(g => g.Count())
                .ToList();
            foreach (var groupe in parFormation)
            {
                FormationsLibelles.Add(groupe.Key);
                FormationsEnAttente.Add(groupe.Count(d => d.Statut == StatutDemande.EnAttente));
                FormationsValidees.Add(groupe.Count(d => d.Statut == StatutDemande.Validee));
                FormationsRefusees.Add(groupe.Count(d => d.Statut == StatutDemande.Refusee));
            }
            FormationPlusDemandee = parFormation.FirstOrDefault()?.First().Formation?.Intitule;

            // Graphique 3 : taux de remplissage des sessions à venir
            foreach (var session in sessionsAVenir)
            {
                SessionsLibelles.Add($"{session.Formation?.Code} ({session.DateDebut:dd/MM})");
                SessionsRemplissage.Add(Math.Round(100.0 * session.Inscriptions.Count / session.NombreMaxParticipants, 1));
            }

            // Graphique 4 : nombre de demandes sur les 6 derniers mois
            var culture = CultureInfo.GetCultureInfo("fr-FR");
            var debutMois = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            for (var i = 5; i >= 0; i--)
            {
                var mois = debutMois.AddMonths(-i);
                MoisLibelles.Add(mois.ToString("MMM yyyy", culture));
                MoisDemandes.Add(demandes.Count(d => d.DateDemande >= mois && d.DateDemande < mois.AddMonths(1)));
            }
        }
    }
}
