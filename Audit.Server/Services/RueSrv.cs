using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class RueSrv
    {
        private readonly AuditDbContext _context;

        public RueSrv(AuditDbContext context)
        {
            _context = context;
        }
        public async Task createRue(RueDTO rueDTO)
        {
            RueDTO rue = new RueDTO();
            _context.Rues.Add(new Rue
            {
                Id = Guid.NewGuid(),
                Nom = rueDTO.Nom
            });
            await _context.SaveChangesAsync();
        }

        public async Task<List<RueDTO>> getAllRues()
        {
            List<RueDTO> rues = new List<RueDTO>();
            var ruesEntities = await _context.Rues.ToListAsync();
            foreach (var rue in ruesEntities)
            {
                rues.Add(new RueDTO
                {
                    Id = rue.Id,
                    Nom = rue.Nom
                });
            }
            return rues;
        }

        public async Task<Rue> getRueById(Guid id)
        {
            var rue = await _context.Rues.FindAsync(id);
            if (rue == null)
                return null;
            return rue;
        }

        public async Task editRue(RueDTO rueDTO)
        {
            var rue = await _context.Rues.FindAsync(rueDTO.Id);
            if (rue != null)
            {
                rue.Nom = rueDTO.Nom;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> estUtilise(Guid id)
        {
            return await _context.Entrees.AnyAsync(e => e.IdRue == id);
        }

        public async Task deleteRue(Rue rue)
        {
            _context.Rues.Remove(rue);
            await _context.SaveChangesAsync();
        }
    }
}
