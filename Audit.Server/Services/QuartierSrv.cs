using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class QuartierSrv
    {
        private readonly AuditDbContext _context;

        public QuartierSrv(AuditDbContext context)
        {
            _context = context;
        }
        public async Task createQuartier(QuartierDTO quartierDTO)
        {
            QuartierDTO quartier = new QuartierDTO();
            _context.Quartiers.Add(new Quartier
            {
                Id = Guid.NewGuid(),
                Nom = quartierDTO.Nom
            });
            await _context.SaveChangesAsync();
        }

        public async Task<List<QuartierDTO>> getAllQuartiers()
        {
            List<QuartierDTO> quartiers = new List<QuartierDTO>();
            var quartiersEntities = await _context.Quartiers.ToListAsync();
            foreach (var quartier in quartiersEntities)
            {
                quartiers.Add(new QuartierDTO
                {
                    Id = quartier.Id,
                    Nom = quartier.Nom
                });
            }
            return quartiers;
        }

        public async Task<Quartier> getQuartierById(Guid id)
        {
            var quartier = await _context.Quartiers.FindAsync(id);
            if (quartier == null)
                return null;
            return quartier;
        }

        public async Task editQuartier(QuartierDTO quartierDTO)
        {
            var quartier = await _context.Quartiers.FindAsync(quartierDTO.Id);
            if (quartier != null)
            {
                quartier.Nom = quartierDTO.Nom;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> estUtilise(Guid id)
        {
            return await _context.Entrees.AnyAsync(e => e.IdQuartier == id);
        }

        public async Task deleteQuartier(Quartier quartier)
        {
            _context.Quartiers.Remove(quartier);
            await _context.SaveChangesAsync();
        }
    }
}
