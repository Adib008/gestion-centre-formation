using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Services
{
    // Règles métier communes à la création (US09) et à la modification (US10) d'une session
    public static class ReglesSession
    {
        // Retourne la liste des erreurs : clé = champ du formulaire, valeur = message
        public static async Task<List<KeyValuePair<string, string>>> VerifierAsync(
            ApplicationDbContext context,
            UserManager<Utilisateur> userManager,
            Session session,
            int? idSessionModifiee = null)
        {
            var erreurs = new List<KeyValuePair<string, string>>();

            // La session doit commencer dans le futur
            if (session.DateDebut.Date <= DateTime.Today)
            {
                erreurs.Add(new("Session.DateDebut", "La date de début doit être dans le futur."));
            }

            // La formation choisie doit exister
            if (!await context.Formations.AnyAsync(f => f.Id == session.FormationId))
            {
                erreurs.Add(new("Session.FormationId", "La formation choisie n'existe pas."));
            }

            // Le formateur choisi doit exister et avoir le rôle Formateur
            var formateur = await userManager.FindByIdAsync(session.FormateurId);
            if (formateur == null || !await userManager.IsInRoleAsync(formateur, Roles.Formateur))
            {
                erreurs.Add(new("Session.FormateurId", "Le formateur choisi n'existe pas."));
            }
            else
            {
                // RM06 : un formateur ne peut pas avoir deux sessions qui se chevauchent
                var idAIgnorer = idSessionModifiee ?? 0;
                var sessionEnConflit = await context.Sessions
                    .Include(s => s.Formation)
                    .Where(s => s.FormateurId == session.FormateurId
                             && s.Id != idAIgnorer
                             && s.DateDebut.Date <= session.DateFin.Date
                             && s.DateFin.Date >= session.DateDebut.Date)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (sessionEnConflit != null)
                {
                    erreurs.Add(new("Session.FormateurId",
                        $"{formateur.NomComplet} anime déjà « {sessionEnConflit.Formation?.Intitule} » " +
                        $"du {sessionEnConflit.DateDebut:dd/MM/yyyy} au {sessionEnConflit.DateFin:dd/MM/yyyy}."));
                }
            }

            return erreurs;
        }

        // Listes déroulantes du formulaire : formations et formateurs
        public static async Task<(SelectList Formations, SelectList Formateurs)> ChargerChoixAsync(
            ApplicationDbContext context,
            UserManager<Utilisateur> userManager)
        {
            var formations = await context.Formations
                .OrderBy(f => f.Intitule)
                .Select(f => new { f.Id, Libelle = f.Code + " - " + f.Intitule })
                .AsNoTracking()
                .ToListAsync();

            var formateurs = (await userManager.GetUsersInRoleAsync(Roles.Formateur))
                .OrderBy(u => u.Nom).ThenBy(u => u.Prenom)
                .Select(u => new
                {
                    u.Id,
                    Libelle = string.IsNullOrWhiteSpace(u.Specialite) ? u.NomComplet : $"{u.NomComplet} ({u.Specialite})"
                });

            return (new SelectList(formations, "Id", "Libelle"),
                    new SelectList(formateurs, "Id", "Libelle"));
        }
    }
}
