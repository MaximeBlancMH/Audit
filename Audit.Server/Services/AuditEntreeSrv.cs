using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class AuditEntreeSrv
    {
        private readonly AuditDbContext _context;
        private readonly IConfiguration _config;

        public AuditEntreeSrv(AuditDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<List<AuditDTO>> GetAllAsync()
        {
            return await _context.AuditEntrees.Select(a => new AuditDTO
            {
                Id = a.Id,
                IdObserve = a.IdCdq,
                IdEntree = a.IdEntree,
                IdCampagne = a.IdCampagne,
                Date = a.DateAudit,
                EstSigne = a.EstSigne,
                Infos = a.Infos,
                Vitres = a.Vitres,
                Commentaires = a.Commentaires,
                Notes = a.AuditSousParties.Select(n => new NoteSousPartieDTO
                {
                    IdSousPartie = n.IdSousPartie,
                    Note = n.Note
                }).ToList()
            }).ToListAsync();
        }

        public async Task SaveAudit(AuditDTO audit)
        {
            Guid id = Guid.NewGuid();
            var a = new AuditEntree
            {
                Id = id,
                DateAudit = audit.Date,
                EstSigne = audit.EstSigne,
                Commentaires = audit.Commentaires,
                Infos = audit.Infos,
                Vitres = audit.Vitres,
                IdCampagne = audit.IdCampagne,
                IdCdq = audit.IdObserve,
                IdEntree = audit.IdEntree
            };

            List<AuditSousPartie> notes = new List<AuditSousPartie>();
            foreach(var note in audit.Notes)
            {
                AuditSousPartie tmp = new AuditSousPartie
                {
                    IdAudit = id,
                    IdSousPartie = note.IdSousPartie,
                    Note = note.Note
                };
                notes.Add(tmp);
            }

            a.AuditSousParties = notes;
            a.IdAuditeur = Guid.Parse(_config["IdUser"]);

            _context.AuditEntrees.Add(a);
            await _context.SaveChangesAsync();
        }

        public async Task<CampagneDTO?> GetNextCampagne(Guid idEntree)
        {
            int annee = DateTime.Now.Year;

            var campagnesFaites = await _context.AuditEntrees
                .Where(a => a.IdEntree == idEntree && a.DateAudit.Year == annee)
                .Select(a => a.IdCampagne)
                .ToListAsync();

            var nextCampagne = await _context.Campagnes
                .Where(c => !campagnesFaites.Contains(c.Id))
                .OrderBy(c => c.Numero)
                .FirstOrDefaultAsync();
            
            return nextCampagne is null ? null : new CampagneDTO
            {
                Id = nextCampagne.Id,
                Annee = nextCampagne.Annee,
                Numero = nextCampagne.Numero
            };
        }
    }
}
