using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using GestionCentreFormation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Sessions
{
    public class InscritsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public InscritsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Session Session { get; set; } = new();

        public IList<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var session = await _context.Sessions
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .Include(s => s.Inscriptions)
                    .ThenInclude(i => i.DemandeInscription)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            Session = session;
            Inscriptions = session.Inscriptions
                .OrderBy(i => i.DemandeInscription?.Nom)
                .ThenBy(i => i.DemandeInscription?.Prenom)
                .ToList();

            return Page();
        }

        // Export CSV de la liste des inscrits (feuille d'émargement, envoi au formateur...)
        public async Task<IActionResult> OnGetExportAsync(int id)
        {
            var resultat = await OnGetAsync(id);
            if (resultat is not PageResult)
            {
                return resultat;
            }

            var contenu = ExportCsv.Generer(
                new[] { "Nom", "Prénom", "Adresse électronique", "Date d'inscription", "Formation", "Session", "Formateur" },
                Inscriptions.Select(i => new string?[]
                {
                    i.DemandeInscription?.Nom,
                    i.DemandeInscription?.Prenom,
                    i.DemandeInscription?.Email,
                    i.DateInscription.ToString("dd/MM/yyyy"),
                    Session.Formation?.Intitule,
                    $"{Session.DateDebut:dd/MM/yyyy} - {Session.DateFin:dd/MM/yyyy}",
                    Session.Formateur?.NomComplet
                }));

            return File(contenu, "text/csv", ExportCsv.NomFichier($"inscrits_{Session.Formation?.Code}"));
        }
    }
}
