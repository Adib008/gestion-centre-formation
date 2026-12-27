using System.ComponentModel.DataAnnotations;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Responsable.Formateurs
{
    public class CreateModel : PageModel
    {
        private readonly UserManager<Utilisateur> _userManager;

        public CreateModel(UserManager<Utilisateur> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public FormateurInput Input { get; set; } = new();

        public class FormateurInput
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

            [Required(ErrorMessage = "La spécialité est obligatoire.")]
            [StringLength(100)]
            [Display(Name = "Spécialité")]
            public string Specialite { get; set; } = string.Empty;

            [Required(ErrorMessage = "Le mot de passe provisoire est obligatoire.")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mot de passe provisoire")]
            public string MotDePasse { get; set; } = string.Empty;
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

            var formateur = new Utilisateur
            {
                UserName = Input.Email,
                Email = Input.Email,
                EmailConfirmed = true,
                Nom = Input.Nom.Trim(),
                Prenom = Input.Prenom.Trim(),
                Specialite = Input.Specialite.Trim()
            };

            var resultat = await _userManager.CreateAsync(formateur, Input.MotDePasse);
            if (!resultat.Succeeded)
            {
                foreach (var erreur in resultat.Errors)
                {
                    var message = erreur.Code is "DuplicateUserName" or "DuplicateEmail"
                        ? "Un compte existe déjà avec cette adresse électronique."
                        : erreur.Description;
                    ModelState.AddModelError(string.Empty, message);
                }
                return Page();
            }

            await _userManager.AddToRoleAsync(formateur, Roles.Formateur);

            TempData["Succes"] = $"Le compte du formateur {formateur.NomComplet} a été créé.";
            return RedirectToPage("./Index");
        }
    }
}
