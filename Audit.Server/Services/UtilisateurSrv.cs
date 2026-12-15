using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using System.Security.Claims;

namespace Audit.Server.Services
{
    public class UtilisateurSrv
    {
        private readonly AuditDbContext _context;

        public UtilisateurSrv(AuditDbContext context)
        {
            _context = context;
        }

        public async Task<Utilisateur?> GetUtilisateurConnecte(ClaimsPrincipal user)
        {
            string? oid = user.GetObjectId();
            if (oid is null)
                return null;

            string? email = user.FindFirst("preferred_username")?.Value
                         ?? user.FindFirst("upn")?.Value
                         ?? user.FindFirst(ClaimTypes.Upn)?.Value;
            return await GetUtilisateurConnecte(Guid.Parse(oid), email);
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
                    Role = utilisateur.Role,
                    Actif = utilisateur.Actif
                });
            }
            return utilisateurs;
        }

        public async Task<Utilisateur?> GetUtilisateurConnecte(Guid oid, string? email)
        {
            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.EntraObjectId == oid && u.Actif);
            if (utilisateur is not null)
                return utilisateur;

            if (string.IsNullOrWhiteSpace(email))
                return null;

            utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.EntraObjectId == null && u.Actif && u.Email == email);
            if (utilisateur is null)
                return null;

            utilisateur.EntraObjectId = oid;
            await _context.SaveChangesAsync();
            return utilisateur;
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

        // Renvoie false si l'utilisateur n'existe pas
        public async Task<bool> editUtilisateur(UtilisateurDTO user)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(user.Id);
            if (utilisateur is null)
                return false;
            utilisateur.Actif = user.Actif;
            utilisateur.Nom = user.Nom;
            utilisateur.Prenom = user.Prenom;
            utilisateur.Email = user.Email;
            utilisateur.Role = user.Role;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Utilisateur?> GetById(Guid id)
        {
            return await _context.Utilisateurs.FindAsync(id);
        }

        // Utilisé dans un audit (auditeur ou agent observé) ou attribué à une entrée
        public async Task<bool> EstUtilise(Guid id)
        {
            return await _context.AuditEntrees.AnyAsync(a => a.IdAuditeur == id || a.IdCdq == id)
                || await _context.Entrees.AnyAsync(e => e.IdCdq == id);
        }

        public async Task deleteUtilisateur(Utilisateur user)
        {
            _context.Utilisateurs.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
