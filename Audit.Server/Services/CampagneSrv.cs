using Audit.Server.Data;
using Audit.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class CampagneSrv
    {
        private readonly AuditDbContext _context;

        public CampagneSrv(AuditDbContext context)
        {
            _context = context;
        }

        public async Task creerCampagne(int annee)
        {
            bool existe = await _context.Campagnes.AnyAsync(c => c.Annee == annee);
            if (existe)
                return;

            var campagnes = Enumerable.Range(1, 4)
                .Select(numero => new Campagne { Id = Guid.NewGuid(), Annee = annee, Numero = numero })
                .ToList();
            _context.Campagnes.AddRange(campagnes);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Deux requêtes en même temps : l'autre a déjà créé les campagnes (index unique annee + numero)
                foreach (var c in campagnes)
                    _context.Entry(c).State = EntityState.Detached;
            }
        }
    }
}
