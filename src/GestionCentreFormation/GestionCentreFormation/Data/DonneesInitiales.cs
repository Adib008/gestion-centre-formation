using GestionCentreFormation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.Data
{
    // Crée la base, les rôles et des données de démonstration au premier démarrage
    public static class DonneesInitiales
    {
        public static async Task InitialiserAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<Utilisateur>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Applique les migrations (crée la base si elle n'existe pas)
            await context.Database.MigrateAsync();

            foreach (var role in Roles.Tous)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Comptes de démonstration (à changer en production)
            await CreerUtilisateurAsync(userManager, "responsable@centre.ma", "Responsable@2026",
                "Alaoui", "Karim", null, Roles.Responsable);
            await CreerUtilisateurAsync(userManager, "formateur1@centre.ma", "Formateur@2026",
                "Bennani", "Salma", "Développement web", Roles.Formateur);
            await CreerUtilisateurAsync(userManager, "formateur2@centre.ma", "Formateur@2026",
                "Tazi", "Youssef", "Data et intelligence artificielle", Roles.Formateur);
            await CreerUtilisateurAsync(userManager, "candidat@centre.ma", "Candidat@2026",
                "El Idrissi", "Imane", null, Roles.Candidat);

            if (!await context.Formations.AnyAsync())
            {
                context.Formations.AddRange(
                    new Formation
                    {
                        Code = "WEB-101",
                        Intitule = "Développement web avec ASP.NET Core",
                        Description = "Créer des applications web avec C#, Razor Pages et Entity Framework Core.",
                        DureeHeures = 40,
                        Tarif = 4500m
                    },
                    new Formation
                    {
                        Code = "DATA-201",
                        Intitule = "Analyse de données avec Python",
                        Description = "Manipuler, nettoyer et visualiser des données avec Pandas et Matplotlib.",
                        DureeHeures = 30,
                        Tarif = 3800m
                    },
                    new Formation
                    {
                        Code = "IA-301",
                        Intitule = "Introduction au Machine Learning",
                        Description = "Comprendre et appliquer les principaux algorithmes d'apprentissage automatique.",
                        DureeHeures = 45,
                        Tarif = 5200m
                    },
                    new Formation
                    {
                        Code = "SEC-110",
                        Intitule = "Bases de la cybersécurité",
                        Description = "Découvrir les menaces courantes et les bonnes pratiques de sécurité.",
                        DureeHeures = 24,
                        Tarif = 3000m
                    });

                await context.SaveChangesAsync();
            }
        }

        private static async Task CreerUtilisateurAsync(UserManager<Utilisateur> userManager,
            string email, string motDePasse, string nom, string prenom, string? specialite, string role)
        {
            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;
            }

            var utilisateur = new Utilisateur
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Nom = nom,
                Prenom = prenom,
                Specialite = specialite
            };

            var resultat = await userManager.CreateAsync(utilisateur, motDePasse);
            if (resultat.Succeeded)
            {
                await userManager.AddToRoleAsync(utilisateur, role);
            }
        }
    }
}
