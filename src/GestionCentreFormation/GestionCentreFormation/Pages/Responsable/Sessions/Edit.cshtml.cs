using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using GestionCentreFormation.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Sessions
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Session Session { get; set; } = new();

        public int NombreInscrits { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var session = await _context.Sessions
                .Include(s => s.Inscriptions)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            // Une session déjà commencée n'est plus modifiable
            if (session.EstCommencee)
            {
                TempData["Erreur"] = "Cette session a déjà commencé : elle ne peut plus être modifiée.";
                return RedirectToPage("/Responsable/Formations/Details", new { id = session.FormationId });
            }

            Session = session;
            NombreInscrits = session.Inscriptions.Count;
            await ChargerChoixAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var sessionExistante = await _context.Sessions
                .Include(s => s.Inscriptions)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sessionExistante == null)
            {
                return NotFound();
            }

            if (sessionExistante.EstCommencee)
            {
                TempData["Erreur"] = "Cette session a déjà commencé : elle ne peut plus être modifiée.";
                return RedirectToPage("/Responsable/Formations/Details", new { id = sessionExistante.FormationId });
            }

            NombreInscrits = sessionExistante.Inscriptions.Count;

            // Mêmes règles que la création, en ignorant la session modifiée elle-même
            var erreurs = await ReglesSession.VerifierAsync(_context, _userManager, Session, id);
            foreach (var erreur in erreurs)
            {
                ModelState.AddModelError(erreur.Key, erreur.Value);
            }

            // RM04 : on ne descend pas sous le nombre de candidats déjà inscrits
            if (Session.NombreMaxParticipants < NombreInscrits)
            {
                ModelState.AddModelError("Session.NombreMaxParticipants",
                    $"La session a déjà {NombreInscrits} inscrits : le maximum ne peut pas être inférieur.");
            }

            // Des candidats sont inscrits à cette formation : on ne la change pas
            if (NombreInscrits > 0 && Session.FormationId != sessionExistante.FormationId)
            {
                ModelState.AddModelError("Session.FormationId",
                    "Des candidats sont déjà inscrits : la formation de cette session ne peut plus changer.");
            }

            if (!ModelState.IsValid)
            {
                await ChargerChoixAsync();
                return Page();
            }

            // On met à jour uniquement les champs modifiables
            sessionExistante.FormationId = Session.FormationId;
            sessionExistante.FormateurId = Session.FormateurId;
            sessionExistante.DateDebut = Session.DateDebut;
            sessionExistante.DateFin = Session.DateFin;
            sessionExistante.NombreMaxParticipants = Session.NombreMaxParticipants;

            await _context.SaveChangesAsync();

            TempData["Succes"] = "La session a été modifiée.";
            return RedirectToPage("/Responsable/Formations/Details", new { id = sessionExistante.FormationId });
        }

        private async Task ChargerChoixAsync()
        {
            var choix = await ReglesSession.ChargerChoixAsync(_context, _userManager);
            ViewData["Formations"] = choix.Formations;
            ViewData["Formateurs"] = choix.Formateurs;
        }
    }
}
