using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Compte
{
    public class DeconnexionModel : PageModel
    {
        private readonly SignInManager<Utilisateur> _signInManager;

        public DeconnexionModel(SignInManager<Utilisateur> signInManager)
        {
            _signInManager = signInManager;
        }

        // La déconnexion se fait uniquement en POST (protection contre les liens piégés)
        public IActionResult OnGet() => RedirectToPage("/Index");

        public async Task<IActionResult> OnPostAsync()
        {
            await _signInManager.SignOutAsync();
            TempData["Succes"] = "Vous êtes déconnecté.";
            return RedirectToPage("/Index");
        }
    }
}
