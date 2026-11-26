using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class SousPartieSrv
    {
        private readonly AuditDbContext _context;

        public SousPartieSrv(AuditDbContext context)
        {
            _context = context;
        }

        public async Task<bool> estUtilisee(SousPartie partie)
        {
            return await _context.AuditSousParties.AnyAsync(a => a.IdSousPartie == partie.Id);
        }

        public async Task<SousPartie> getSousPartieById(Guid id)
        {
            var ss = await _context.SousParties.FindAsync(id);
            return ss;
        }

        public async Task addSousPartie(SousPartieDTO ssPartie)
        {
            int nbSsParties = await _context.SousParties.Where(s => s.IdPartie == ssPartie.IdPartie).CountAsync();
            if (ssPartie.Ordre > nbSsParties)
                ssPartie.Ordre = nbSsParties + 1;
            var partie = new SousPartie
            {
                Id = Guid.NewGuid(),
                Nom = ssPartie.Nom,
                Ordre = ssPartie.Ordre,
                Actif = ssPartie.Actif,
                IdPartie = ssPartie.IdPartie
            };
            _context.SousParties.Add(partie);
            await _context.SaveChangesAsync();
        }

        public async Task editSousPartie(SousPartieDTO ssPartie)
        {
            var partie = await _context.SousParties.FindAsync(ssPartie.Id);
            if (partie != null)
            {
                int nbSsParties = await _context.SousParties.Where(s => s.IdPartie == ssPartie.IdPartie).CountAsync();
                if (ssPartie.Ordre > nbSsParties)
                    ssPartie.Ordre = nbSsParties;
                if (ssPartie.Ordre < partie.Ordre)
                {
                    var partiesAfter = await getSousPartiesBetween(ssPartie.Ordre, partie.Ordre - 1, ssPartie.IdPartie);
                    foreach (var p in partiesAfter)
                        p.Ordre++;
                }
                if (ssPartie.Ordre > partie.Ordre)
                {
                    var partiesAfter = await getSousPartiesBetween(partie.Ordre + 1, ssPartie.Ordre, ssPartie.IdPartie);
                    foreach (var p in partiesAfter)
                        p.Ordre--;
                }
                partie.Nom = ssPartie.Nom;
                partie.Ordre = ssPartie.Ordre;
                partie.Actif = ssPartie.Actif;

                await _context.SaveChangesAsync();
            }
        }

        public async Task deleteSousPartie(SousPartie ssPartie)
        {
            var partie = await _context.SousParties.FindAsync(ssPartie.Id);
            if (partie != null)
            {
                var partiesAfter = await getSousPartiesBetween(partie.Ordre + 1, int.MaxValue, partie.IdPartie);
                foreach (var p in partiesAfter)
                    p.Ordre--;
                _context.SousParties.Remove(partie);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<SousPartie>> getSousPartiesBetween(int low, int high, Guid id)
        {
            var partiesEntities = await _context.SousParties
                .Where(s => s.IdPartie == id)
                .Where(p => p.Ordre >= low && p.Ordre <= high)
                .ToListAsync();
            if (partiesEntities == null)
                return null;
            return partiesEntities;
        }
    }
}
