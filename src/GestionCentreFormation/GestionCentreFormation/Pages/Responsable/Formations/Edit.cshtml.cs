using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Formations
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Formation Formation { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var formation = await _context.Formations.FindAsync(id);
            if (formation == null)
            {
                return NotFound();
            }

            Formation = formation;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var formationExistante = await _context.Formations.FindAsync(id);
            if (formationExistante == null)
            {
                return NotFound();
            }

            Formation.Code = Formation.Code.Trim().ToUpperInvariant();

            // Le code reste unique (on ignore la formation modifiée elle-même)
            if (await _context.Formations.AnyAsync(f => f.Code == Formation.Code && f.Id != id))
            {
                ModelState.AddModelError("Formation.Code", "Ce code est déjà utilisé par une autre formation.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // On met à jour uniquement les champs modifiables
            formationExistante.Code = Formation.Code;
            formationExistante.Intitule = Formation.Intitule;
            formationExistante.Description = Formation.Description;
            formationExistante.DureeHeures = Formation.DureeHeures;
            formationExistante.Tarif = Formation.Tarif;

            await _context.SaveChangesAsync();

            TempData["Succes"] = $"La formation « {formationExistante.Intitule} » a été modifiée.";
            return RedirectToPage("./Index");
        }
    }
}
