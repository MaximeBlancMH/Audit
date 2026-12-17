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

            var adresses = new[] { "email", ClaimTypes.Email, "preferred_username", "upn", ClaimTypes.Upn }
                .Select(type => user.FindFirst(type)?.Value)
                .Where(valeur => !string.IsNullOrWhiteSpace(valeur))
                .Select(valeur => valeur!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            return await GetUtilisateurConnecte(Guid.Parse(oid), adresses);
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

        public async Task<Utilisateur?> GetUtilisateurConnecte(Guid oid, List<string> adresses)
        {
            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.EntraObjectId == oid && u.Actif);
            if (utilisateur is not null)
                return utilisateur;

            if (adresses.Count == 0)
                return null;

            utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.EntraObjectId == null && u.Actif && u.Email != null && adresses.Contains(u.Email));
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
