using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Services
{
    public class AuditEntreeSrv
    {
        private readonly AuditDbContext _context;
        private readonly CampagneSrv _campagneSrv;

        public AuditEntreeSrv(AuditDbContext context, CampagneSrv campagneSrv)
        {
            _context = context;
            _campagneSrv = campagneSrv;
        }

        public async Task<bool> Existe(Guid id)
        {
            return await _context.AuditEntrees.AnyAsync(a => a.Id == id);
        }

        public async Task<AuditDTO?> GetAuditById(Guid id)
        {
            return await _context.AuditEntrees
                .Where(a => a.Id == id)
                .Select(a => new AuditDTO
                {
                    Id = a.Id,
                    IdObserve = a.IdCdq,
                    IdAuditeur = a.IdAuditeur,
                    IdEntree = a.IdEntree,
                    IdCampagne = a.IdCampagne,
                    Date = a.DateAudit,
                    EstSigne = a.EstSigne,
                    Infos = a.Infos,
                    Vitres = a.Vitres,
                    Prestation = a.Prestation,
                    Commentaires = a.Commentaires,
                    Notes = a.AuditSousParties.Select(n => new NoteSousPartieDTO
                    {
                        IdSousPartie = n.IdSousPartie,
                        Note = n.Note
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Guid> SaveAudit(AuditDTO audit, Guid idAuditeur)
        {

            Guid id = audit.Id != Guid.Empty ? audit.Id : Guid.NewGuid();
            var a = new AuditEntree
            {
                Id = id,
                DateAudit = audit.Date,
                EstSigne = audit.EstSigne,
                Commentaires = audit.Commentaires,
                Infos = audit.Infos,
                Vitres = audit.Vitres,
                Prestation = audit.Prestation,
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
            a.IdAuditeur = idAuditeur;

            _context.AuditEntrees.Add(a);
            await _context.SaveChangesAsync();
            return id;
        }

        public async Task<CampagneDTO?> GetNextCampagne(Guid idEntree, int? anneeAudit = null)
        {
            int annee = anneeAudit ?? DateTime.Now.Year;
            await _campagneSrv.creerCampagne(annee);

            var campagnesFaites = await _context.AuditEntrees
                .Where(a => a.IdEntree == idEntree && a.IdCampagneNavigation.Annee == annee)
                .Select(a => a.IdCampagne)
                .ToListAsync();

            var nextCampagne = await _context.Campagnes
                .Where(c => c.Annee == annee && !campagnesFaites.Contains(c.Id))
                .OrderBy(c => c.Numero)
                .FirstOrDefaultAsync();
            
            return nextCampagne is null ? null : new CampagneDTO
            {
                Id = nextCampagne.Id,
                Annee = nextCampagne.Annee,
                Numero = nextCampagne.Numero
            };
        }

        public async Task<List<int>> GetAnnees()
        {
            return await _context.Campagnes
                .Select(c => c.Annee)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();
        }

        public async Task<List<MoyenneAgentDTO>> GetMoyennesAgents(int annee)
        {
            var audits = await _context.AuditEntrees
                .Where(a => a.IdCampagneNavigation.Annee == annee)
                .Select(a => new
                {
                    a.IdCdq,
                    a.IdCdqNavigation.Prenom,
                    a.IdCdqNavigation.Nom,
                    a.IdCampagneNavigation.Numero,
                    Note = a.AuditSousParties.Where(n => n.Note != null).Average(n => (double?)n.Note)
                })
                .ToListAsync();

            return audits
                .Where(a => a.Note != null)
                .GroupBy(a => a.IdCdq)
                .Select(g => new MoyenneAgentDTO
                {
                    IdAgent = g.Key,
                    Agent = $"{g.First().Prenom} {g.First().Nom}".Trim(),
                    NbAudits = g.Count(),
                    Moyenne = g.Average(a => a.Note!.Value),
                    Campagnes = Enumerable.Range(1, 4).Select(numero =>
                    {
                        var notes = g.Where(a => a.Numero == numero).Select(a => a.Note!.Value).ToList();
                        return new MoyenneCampagneDTO
                        {
                            Numero = numero,
                            NbAudits = notes.Count,
                            Moyenne = notes.Count > 0 ? notes.Average() : 0
                        };
                    }).ToList()
                })
                .OrderBy(a => a.Agent)
                .ToList();
        }
    }
}
