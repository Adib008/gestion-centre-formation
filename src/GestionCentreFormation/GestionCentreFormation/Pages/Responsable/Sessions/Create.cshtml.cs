using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using GestionCentreFormation.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Responsable.Sessions
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Session Session { get; set; } = new();

        // formationId (optionnel) : la formation est déjà choisie quand on vient de sa fiche
        public async Task OnGetAsync(int? formationId)
        {
            Session.FormationId = formationId ?? 0;
            Session.DateDebut = DateTime.Today.AddDays(7);
            Session.DateFin = DateTime.Today.AddDays(11);
            Session.NombreMaxParticipants = 20;

            await ChargerChoixAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var erreurs = await ReglesSession.VerifierAsync(_context, _userManager, Session);
            foreach (var erreur in erreurs)
            {
                ModelState.AddModelError(erreur.Key, erreur.Value);
            }

            if (!ModelState.IsValid)
            {
                await ChargerChoixAsync();
                return Page();
            }

            _context.Sessions.Add(Session);
            await _context.SaveChangesAsync();

            TempData["Succes"] = $"La session du {Session.DateDebut:dd/MM/yyyy} au {Session.DateFin:dd/MM/yyyy} a été créée.";
            return RedirectToPage("/Responsable/Formations/Details", new { id = Session.FormationId });
        }

        private async Task ChargerChoixAsync()
        {
            var choix = await ReglesSession.ChargerChoixAsync(_context, _userManager);
            ViewData["Formations"] = choix.Formations;
            ViewData["Formateurs"] = choix.Formateurs;
        }
    }
}
