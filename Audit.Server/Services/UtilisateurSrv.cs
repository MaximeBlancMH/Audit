using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class UtilisateurSrv
    {
        private readonly AuditDbContext _context;

        public UtilisateurSrv(AuditDbContext context)
        {
            _context = context;
        }

        public async Task<List<UtilisateurDTO>> getAllUtilisateurs()
        {
            List<UtilisateurDTO> utilisateurs = new List<UtilisateurDTO>();
            var utilisateursEntities = await _context.Utilisateurs
                .OrderBy(u => u.Nom)
                .ThenBy(u => u.Prenom)
                .ToListAsync();
            foreach (var utilisateur in utilisateursEntities)
            {
                utilisateurs.Add(new UtilisateurDTO
                {
                    Id = utilisateur.Id,
                    Nom = utilisateur.Nom,
                    Prenom = utilisateur.Prenom,
                    Email = utilisateur.Email,
                    Role = utilisateur.Role
                });
            }
            return utilisateurs;
        }

        public async Task addUtilisateur(UtilisateurDTO user)
        {
            var utilisateur = new Utilisateur
            {
                Id = Guid.NewGuid(),
                Actif = user.Actif,
                Email = user.Email,
                Nom = user.Nom,
                Prenom = user.Prenom,
                Role = user.Role
            };
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();
        }

        public async Task editUtilisateur(UtilisateurDTO user)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(user.Id);
            utilisateur.Actif = user.Actif;
            utilisateur.Nom = user.Nom;
            utilisateur.Prenom = user.Prenom;
            utilisateur.Email = user.Email;
            utilisateur.Role = user.Role;
            await _context.SaveChangesAsync();
        }

        public async Task deleteUtilisateur(Guid id)
        {
            var user = await _context.Utilisateurs.FindAsync(id);

            if (user.AuditEntreeIdAuditeurNavigations?.Count() > 0 || user.AuditEntreeIdCdqNavigations?.Count() > 0)
            {
                _context.Utilisateurs.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
