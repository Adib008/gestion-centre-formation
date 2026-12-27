using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Responsable.Formateurs
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<Utilisateur> _userManager;

        public IndexModel(UserManager<Utilisateur> userManager)
        {
            _userManager = userManager;
        }

        public IList<Utilisateur> Formateurs { get; set; } = new List<Utilisateur>();

        public async Task OnGetAsync()
        {
            var formateurs = await _userManager.GetUsersInRoleAsync(Roles.Formateur);
            Formateurs = formateurs.OrderBy(f => f.Nom).ThenBy(f => f.Prenom).ToList();
        }
    }
}
