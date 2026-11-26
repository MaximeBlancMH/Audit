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

            for (int numero = 1; numero <= 4; numero++)
            {
                _context.Campagnes.Add(new Campagne
                {
                    Id = Guid.NewGuid(),
                    Annee = annee,
                    Numero = numero
                });
            }
            await _context.SaveChangesAsync();
        }
    }
}
