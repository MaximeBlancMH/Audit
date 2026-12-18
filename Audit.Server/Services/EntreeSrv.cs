using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class EntreeSrv
    {
        private readonly AuditDbContext _context;

        public EntreeSrv(AuditDbContext context)
        {
            _context = context;
        }

        public async Task<Entree?> GetEntreeById(Guid id)
        {
            return await _context.Entrees.FindAsync(id);
        }

        public async Task<bool> EstUtilisee(Guid id)
        {
            return await _context.AuditEntrees.AnyAsync(a => a.IdEntree == id);
        }

        public async Task<List<Entree>> GetAllAsync()
        {
            return await _context.Entrees
                .Include(e => e.IdQuartierNavigation)
                .Include(e => e.IdRueNavigation)
                .Include(e => e.IdCdqNavigation)
                .OrderBy(e => e.IdQuartierNavigation.Nom)
                .ThenBy(e => e.IdRueNavigation.Nom)
                .ThenBy(e => e.Numero)
                .ToListAsync();
        }

        public async Task<List<(Guid IdEntree, int Numero, Guid IdAudit, Guid IdObserve, string Agent, double Moyenne)>> GetMoyennesAudits(int annee)
        {
            var audits = await _context.AuditEntrees
                .Where(a => a.IdCampagneNavigation.Annee == annee)
                .Select(a => new
                {
                    a.IdEntree,
                    a.IdCampagneNavigation.Numero,
                    a.Id,
                    a.IdCdq,
                    a.IdCdqNavigation.Prenom,
                    a.IdCdqNavigation.Nom,
                    Moyenne = a.AuditSousParties.Where(n => n.Note != null).Average(n => (double?)n.Note)
                })
                .ToListAsync();

            return audits
                .Where(a => a.Moyenne != null)
                .Select(a => (a.IdEntree, a.Numero, a.Id, a.IdCdq, (a.Prenom + " " + a.Nom).Trim(), a.Moyenne!.Value))
                .ToList();
        }

        public async Task CreateEntree(CreateEntreeDTO dto)
        {
            var entree = new Entree
            {
                Id = Guid.NewGuid(),
                IdQuartier = dto.IdQuartier,
                IdRue = dto.IdRue,
                Numero = dto.Numero.ToString(),
                Actif = dto.Actif,
                IdCdq = dto.IdCdq
            };
            _context.Entrees.Add(entree);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateEntree(Guid id, EntreesDTO dto)
        {
            var entree = await _context.Entrees.FindAsync(id);
            if (entree == null)
                return false;

            entree.IdQuartier = dto.IdQuartier;
            entree.IdRue = dto.IdRue;
            entree.Numero = dto.Numero!;
            entree.Actif = dto.Actif;
            entree.IdCdq = dto.IdCdq;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteEntree(Entree entree)
        {
            _context.Entrees.Remove(entree);
            await _context.SaveChangesAsync();
        }
    }
}
