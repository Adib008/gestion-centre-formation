using GestionCentreFormation.Data;
using GestionCentreFormation.Models;

namespace GestionCentreFormation.Services
{
    // Enregistre les événements qui ne passent pas par une table métier,
    // par exemple les connexions réussies ou échouées
    public class JournalAudit
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JournalAudit(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task EnregistrerAsync(string categorie, string action, string utilisateur, string? details = null, bool alerte = false)
        {
            _context.EvenementsAudit.Add(new EvenementAudit
            {
                DateHeure = DateTime.Now,
                Utilisateur = utilisateur.Length > 256 ? utilisateur[..256] : utilisateur,
                Categorie = categorie,
                Action = action,
                Details = details,
                AdresseIp = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString(),
                Alerte = alerte
            });

            await _context.SaveChangesAsync();
        }
    }
}
