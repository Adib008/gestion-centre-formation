using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Pages.Responsable.Formations
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Formation Formation { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Formation.Code = Formation.Code.Trim().ToUpperInvariant();

            // Règle : le code d'une formation est unique
            if (await _context.Formations.AnyAsync(f => f.Code == Formation.Code))
            {
                ModelState.AddModelError("Formation.Code", "Ce code est déjà utilisé par une autre formation.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Formations.Add(Formation);
            await _context.SaveChangesAsync();

            TempData["Succes"] = $"La formation « {Formation.Intitule} » a été ajoutée.";
            return RedirectToPage("./Index");
        }
    }
}
