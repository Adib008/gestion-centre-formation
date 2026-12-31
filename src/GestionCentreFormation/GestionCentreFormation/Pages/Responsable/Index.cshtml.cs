using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable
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

        public int NombreFormations { get; set; }
        public int NombreFormateurs { get; set; }
        public int NombreSessionsAVenir { get; set; }
        public int NombreDemandesEnAttente { get; set; }

        public async Task OnGetAsync()
        {
            NombreFormations = await _context.Formations.CountAsync();
            NombreFormateurs = (await _userManager.GetUsersInRoleAsync(Roles.Formateur)).Count;
            NombreSessionsAVenir = await _context.Sessions.CountAsync(s => s.DateDebut >= DateTime.Today);
            NombreDemandesEnAttente = await _context.DemandesInscription.CountAsync(d => d.Statut == StatutDemande.EnAttente);
        }
    }
}
