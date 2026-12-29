using System.Data;
using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Demandes
{
    public class ValiderModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ValiderModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public DemandeInscription Demande { get; set; } = new();

        // Sessions proposées : même formation, pas commencées, avec des places (RM02, RM03, RM04)
        public IList<Session> SessionsDisponibles { get; set; } = new List<Session>();

        [BindProperty]
        public int SessionId { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var resultat = await ChargerAsync(id);
            if (resultat != null)
            {
                return resultat;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var resultat = await ChargerAsync(id);
            if (resultat != null)
            {
                return resultat;
            }

            // Transaction sérialisable : deux responsables qui valident en même temps
            // ne peuvent pas dépasser le nombre maximal de la session (RM04)
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var session = await _context.Sessions
                .Include(s => s.Inscriptions)
                .FirstOrDefaultAsync(s => s.Id == SessionId);

            if (session == null || session.FormationId != Demande.FormationId)
            {
                ModelState.AddModelError(nameof(SessionId), "Choisissez une session de la formation demandée.");
            }
            else if (session.EstCommencee)
            {
                ModelState.AddModelError(nameof(SessionId), "Cette session a déjà commencé.");
            }
            else if (session.EstComplete)
            {
                ModelState.AddModelError(nameof(SessionId), "Cette session est complète. Choisissez une autre session.");
            }
            else if (await _context.Inscriptions.AnyAsync(i =>
                         i.SessionId == session.Id && i.DemandeInscription!.CandidatId == Demande.CandidatId))
            {
                ModelState.AddModelError(nameof(SessionId), "Ce candidat est déjà inscrit à cette session.");
            }

            if (!ModelState.IsValid)
            {
                await transaction.RollbackAsync();
                return Page();
            }

            // La demande est relue dans la transaction pour vérifier qu'elle est toujours en attente
            var demande = await _context.DemandesInscription.FirstAsync(d => d.Id == id);
            if (demande.Statut != StatutDemande.EnAttente)
            {
                await transaction.RollbackAsync();
                TempData["Erreur"] = "Cette demande a déjà été traitée.";
                return RedirectToPage("./Index");
            }

            _context.Inscriptions.Add(new Inscription
            {
                DemandeInscriptionId = demande.Id,
                SessionId = session!.Id,
                DateInscription = DateTime.Now
            });

            demande.Statut = StatutDemande.Validee;
            demande.DateTraitement = DateTime.Now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Succes"] = $"{demande.Prenom} {demande.Nom} est inscrit(e) à la session du {session.DateDebut:dd/MM/yyyy}.";
            return RedirectToPage("./Index");
        }

        // Charge la demande et les sessions disponibles ; renvoie une redirection si la demande n'est pas traitable
        private async Task<IActionResult?> ChargerAsync(int id)
        {
            var demande = await _context.DemandesInscription
                .Include(d => d.Formation)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null)
            {
                return NotFound();
            }

            if (demande.Statut != StatutDemande.EnAttente)
            {
                TempData["Erreur"] = "Cette demande a déjà été traitée.";
                return RedirectToPage("./Index");
            }

            Demande = demande;

            var sessions = await _context.Sessions
                .Where(s => s.FormationId == demande.FormationId && s.DateDebut > DateTime.Today)
                .Include(s => s.Formateur)
                .Include(s => s.Inscriptions)
                .OrderBy(s => s.DateDebut)
                .AsNoTracking()
                .ToListAsync();

            SessionsDisponibles = sessions.Where(s => !s.EstComplete).ToList();
            return null;
        }
    }
}
