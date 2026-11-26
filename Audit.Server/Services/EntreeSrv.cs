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

        public async Task<List<Tuple<int, double>>> GetMeanAudits(Guid id, string year)
        {
            List<Tuple<int, double>> means = new List<Tuple<int, double>>();
            var audits = await _context.AuditEntrees
                .Include(a => a.AuditSousParties)
                .Include(a => a.IdCampagneNavigation)
                .Where(a => a.IdEntree == id && a.IdCampagneNavigation.Annee.ToString() == year)
                .ToListAsync();
            if (audits == null)
                return means;

            int i = 1;
            foreach (var audit in audits)
            {
                int len = 0;
                double sum = 0;

                foreach (var sousPartie in audit.AuditSousParties)
                {
                    sum += sousPartie.Note ?? 0;
                    len++;
                }

                means.Add(len > 0 ? new Tuple<int, double>(i, sum / len) : new Tuple<int, double>(i, 0));
                i++;
            }

            return means;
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

        public async Task UpdateEntree(Guid id, EntreesDTO dto)
        {
            var entree = await _context.Entrees.FindAsync(id);
            if (entree != null)
            {
                entree.IdQuartier = dto.IdQuartier;
                entree.IdRue = dto.IdRue;
                entree.Numero = dto.Numero.ToString();
                entree.Actif = dto.Actif;
                entree.IdCdq = dto.IdCdq;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteEntree(Entree entree)
        {
            _context.Entrees.Remove(entree);
            await _context.SaveChangesAsync();
        }
    }
}
