using System.ComponentModel.DataAnnotations;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Compte
{
    public class CreerCompteModel : PageModel
    {
        private readonly UserManager<Utilisateur> _userManager;
        private readonly SignInManager<Utilisateur> _signInManager;

        public CreerCompteModel(UserManager<Utilisateur> userManager, SignInManager<Utilisateur> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        public CreerCompteInput Input { get; set; } = new();

        public class CreerCompteInput
        {
            [Required(ErrorMessage = "Le nom est obligatoire.")]
            [StringLength(50)]
            public string Nom { get; set; } = string.Empty;

            [Required(ErrorMessage = "Le prénom est obligatoire.")]
            [StringLength(50)]
            [Display(Name = "Prénom")]
            public string Prenom { get; set; } = string.Empty;

            [Required(ErrorMessage = "L'adresse électronique est obligatoire.")]
            [EmailAddress(ErrorMessage = "L'adresse électronique n'est pas valide.")]
            [Display(Name = "Adresse électronique")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mot de passe")]
            public string MotDePasse { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Compare(nameof(MotDePasse), ErrorMessage = "Les deux mots de passe ne sont pas identiques.")]
            [Display(Name = "Confirmer le mot de passe")]
            public string ConfirmationMotDePasse { get; set; } = string.Empty;
        }

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var candidat = new Utilisateur
            {
                UserName = Input.Email,
                Email = Input.Email,
                Nom = Input.Nom.Trim(),
                Prenom = Input.Prenom.Trim()
            };

            var resultat = await _userManager.CreateAsync(candidat, Input.MotDePasse);
            if (!resultat.Succeeded)
            {
                foreach (var erreur in resultat.Errors)
                {
                    ModelState.AddModelError(string.Empty, TraduireErreur(erreur));
                }
                return Page();
            }

            // Tout nouveau compte créé ici est un compte candidat
            await _userManager.AddToRoleAsync(candidat, Roles.Candidat);
            await _signInManager.SignInAsync(candidat, isPersistent: false);

            TempData["Succes"] = $"Bienvenue {candidat.Prenom} ! Votre compte a été créé.";
            return RedirectToPage("/Catalogue/Index");
        }

        // Messages d'Identity en français
        private static string TraduireErreur(IdentityError erreur) => erreur.Code switch
        {
            "DuplicateUserName" or "DuplicateEmail" => "Un compte existe déjà avec cette adresse électronique.",
            "PasswordTooShort" => "Le mot de passe doit contenir au moins 8 caractères.",
            "PasswordRequiresDigit" => "Le mot de passe doit contenir au moins un chiffre.",
            "PasswordRequiresUpper" => "Le mot de passe doit contenir au moins une majuscule.",
            "PasswordRequiresLower" => "Le mot de passe doit contenir au moins une minuscule.",
            "PasswordRequiresNonAlphanumeric" => "Le mot de passe doit contenir au moins un caractère spécial (ex : @, #, !).",
            _ => erreur.Description
        };
    }
}
