using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class PartieSrv
    {
        private readonly AuditDbContext _context;

        public PartieSrv(AuditDbContext context)
        {
            _context = context;
        }

        public async Task<bool> estUtilisee(Guid id)
        {
            return await _context.AuditSousParties.AnyAsync(a => a.IdSousPartieNavigation.IdPartie == id);
        }
        public async Task createPartie(PartieDTO partieDTO)
        {
            PartieDTO partie = new PartieDTO();
            _context.Parties.Add(new Partie
            {
                Id = Guid.NewGuid(),
                Nom = partieDTO.Nom,
                Ordre = partieDTO.Ordre,
                Actif = partieDTO.Actif
            });
            await _context.SaveChangesAsync();
        }

        public async Task<List<PartieDTO>> getAllParties()
        {
            List<PartieDTO> parties = new List<PartieDTO>();
            var partiesEntities = await _context.Parties
                .Include(p => p.SousParties)
                .ToListAsync();
            foreach (var partie in partiesEntities)
            {
                parties.Add(new PartieDTO
                {
                    Id = partie.Id,
                    Nom = partie.Nom,
                    Ordre = partie.Ordre,
                    Actif = partie.Actif,
                    SousParties = partie.SousParties.Select(sp => new SousPartieDTO
                    {
                        Id = sp.Id,
                        Nom = sp.Nom,
                        Ordre = sp.Ordre,
                        Actif = sp.Actif
                    }).ToList()
                });
            }
            return parties;
        }

        public async Task<Partie> getPartieById(Guid id)
        {
            var partie = await _context.Parties.FindAsync(id);
            if (partie == null)
                return null;
            return partie;
        }

        public async Task editPartie(PartieDTO partieDTO)
        {
            var partie = await _context.Parties.FindAsync(partieDTO.Id);
            if (partie != null)
            {
                if (partieDTO.Ordre < partie.Ordre)
                {
                    var partiesAfter = await getPartiesBetween(partieDTO.Ordre, partie.Ordre - 1);
                    if (partiesAfter != null)
                        foreach (var p in partiesAfter)
                            p.Ordre++;
                }
                if (partieDTO.Ordre > partie.Ordre)
                {
                    var partiesAfter = await getPartiesBetween(partie.Ordre + 1, partieDTO.Ordre);
                    if (partiesAfter != null)
                    {
                        foreach (var p in partiesAfter)
                            if (p.Ordre > 1)
                                p.Ordre--;
                    }
                }
                partie.Nom = partieDTO.Nom;
                partie.Ordre = partieDTO.Ordre;
                partie.Actif = partieDTO.Actif;

                await _context.SaveChangesAsync();
            }
        }

        public async Task deletePartie(Partie partie)
        {
            var sousParties = await _context.SousParties.Where(sp => sp.IdPartie == partie.Id).ToListAsync();
            _context.SousParties.RemoveRange(sousParties);

            var partiesAfter = await getPartiesBetween(partie.Ordre + 1, int.MaxValue);
            foreach (var p in partiesAfter)
                p.Ordre--;

            _context.Parties.Remove(partie);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Partie>> getPartiesBetween(int low, int high)
        {
            if (low > high) // low == high : une seule partie à décaler (déplacement d'une place)
                return null;
            var partiesEntities = await _context.Parties
                .Where(p => p.Ordre >= low && p.Ordre <= high)
                .ToListAsync();
            if (partiesEntities == null)
                return null;
            return partiesEntities;
        }
    }
}
