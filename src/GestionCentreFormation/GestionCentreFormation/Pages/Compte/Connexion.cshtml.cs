using System.ComponentModel.DataAnnotations;
using GestionCentreFormation.Models;
using GestionCentreFormation.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Compte
{
    public class ConnexionModel : PageModel
    {
        private readonly SignInManager<Utilisateur> _signInManager;
        private readonly UserManager<Utilisateur> _userManager;
        private readonly JournalAudit _journal;

        public ConnexionModel(SignInManager<Utilisateur> signInManager, UserManager<Utilisateur> userManager, JournalAudit journal)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _journal = journal;
        }

        [BindProperty]
        public ConnexionInput Input { get; set; } = new();

        // Page demandée avant la connexion
        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public class ConnexionInput
        {
            [Required(ErrorMessage = "L'adresse électronique est obligatoire.")]
            [EmailAddress(ErrorMessage = "L'adresse électronique n'est pas valide.")]
            [Display(Name = "Adresse électronique")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mot de passe")]
            public string MotDePasse { get; set; } = string.Empty;

            [Display(Name = "Se souvenir de moi")]
            public bool SeSouvenir { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resultat = await _signInManager.PasswordSignInAsync(
                Input.Email, Input.MotDePasse, Input.SeSouvenir, lockoutOnFailure: true);

            // Journal d'audit : on garde l'email tenté, jamais le mot de passe
            if (resultat.IsLockedOut)
            {
                await _journal.EnregistrerAsync("Connexion", "Compte bloqué", Input.Email,
                    "Trop d'échecs : compte bloqué 10 minutes", alerte: true);
                ModelState.AddModelError(string.Empty, "Compte bloqué temporairement après plusieurs échecs. Réessayez dans 10 minutes.");
                return Page();
            }

            if (!resultat.Succeeded)
            {
                await _journal.EnregistrerAsync("Connexion", "Échec", Input.Email,
                    "Email ou mot de passe incorrect", alerte: true);

                // Message volontairement général : on ne révèle pas si l'email existe
                ModelState.AddModelError(string.Empty, "Adresse électronique ou mot de passe incorrect.");
                return Page();
            }

            await _journal.EnregistrerAsync("Connexion", "Réussie", Input.Email);

            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }

            // Chaque rôle arrive sur son espace
            var utilisateur = await _userManager.FindByEmailAsync(Input.Email);
            if (utilisateur != null && await _userManager.IsInRoleAsync(utilisateur, Roles.Responsable))
            {
                return RedirectToPage("/Responsable/Index");
            }
            if (utilisateur != null && await _userManager.IsInRoleAsync(utilisateur, Roles.Candidat))
            {
                return RedirectToPage("/Catalogue/Index");
            }
            return RedirectToPage("/Index");
        }
    }
}
