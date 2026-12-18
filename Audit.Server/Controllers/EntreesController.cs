using Microsoft.AspNetCore.Mvc;
using Audit.Shared;
using Audit.Server.Services;
using Audit.Server.Entities;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EntreesController : Controller
    {
        private readonly EntreeSrv _entreeService;
        private readonly UtilisateurSrv _utilisateurSrv;

        public EntreesController(EntreeSrv entreeService, UtilisateurSrv utilisateurSrv)
        {
            _entreeService = entreeService;
            _utilisateurSrv = utilisateurSrv;
        }

        [HttpGet("all")]
        public async Task<List<EntreesDTO>> Entrees()
        {
            List<Entree> entrees = await _entreeService.GetAllAsync();
            List<EntreesDTO> dtos = new List<EntreesDTO>();

            foreach(var e in entrees)
            {
                EntreesDTO eDto = new EntreesDTO
                {
                    Id = e.Id,
                    IdQuartier = e.IdQuartier,
                    IdRue = e.IdRue,
                    Quartier = e.IdQuartierNavigation.Nom,
                    Rue = e.IdRueNavigation.Nom,
                    Numero = e.Numero,
                    Actif = e.Actif,
                    IdCdq = e.IdCdq,
                    Agent = NomCdq(e)
                };
                dtos.Add(eDto);
            }

            return dtos;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEntree(Guid id, EntreesDTO dto)
        {
            return await _entreeService.UpdateEntree(id, dto) ? Ok() : NotFound();
        }

        [HttpGet]
        [AutoriseAgent]
        public async Task<List<EntreesDTO>> AuditsEntree([FromQuery] int? annee)
        {
            int anneeChoisie = annee ?? DateTime.Now.Year;
            List<Entree> entrees = await _entreeService.GetAllAsync();

            var moi = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (moi?.Role == Roles.Agent)
                entrees = entrees.Where(e => e.IdCdq == moi.Id).ToList();

            var auditsParEntree = (await _entreeService.GetMoyennesAudits(anneeChoisie))
                .ToLookup(a => a.IdEntree);

            List<EntreesDTO> dtos = new List<EntreesDTO>();

            foreach (var e in entrees)
            {
                EntreesDTO eDto = new EntreesDTO
                {
                    Id = e.Id,
                    IdCdq = e.IdCdq,
                    Agent = NomCdq(e),
                    Quartier = e.IdQuartierNavigation.Nom,
                    Rue = e.IdRueNavigation.Nom,
                    Numero = e.Numero
                };

                var audits = auditsParEntree[e.Id].ToList();
                foreach (var audit in audits)
                {
                    eDto.AgentsAudits[audit.IdAudit] = audit.Agent;
                    if (audit.IdObserve != e.IdCdq)
                        eDto.AuditsAutreAgent.Add(audit.IdAudit);
                    switch (audit.Numero)
                    {
                        case 1:
                            eDto.Premier_Audit = audit.Moyenne;
                            eDto.IdPremierAudit = audit.IdAudit;
                            break;
                        case 2:
                            eDto.Deuxieme_Audit = audit.Moyenne;
                            eDto.IdDeuxiemeAudit = audit.IdAudit;
                            break;
                        case 3:
                            eDto.Troisieme_Audit = audit.Moyenne;
                            eDto.IdTroisiemeAudit = audit.IdAudit;
                            break;
                        case 4:
                            eDto.Quatrieme_Audit = audit.Moyenne;
                            eDto.IdQuatriemeAudit = audit.IdAudit;
                            break;
                    }
                }
                var auditsAgent = audits.Where(a => a.IdObserve == e.IdCdq).ToList();
                eDto.Moyenne = auditsAgent.Count > 0 ? auditsAgent.Average(a => a.Moyenne) : null;

                dtos.Add(eDto);
            }

            return dtos;
        }


        private static string? NomCdq(Entree e)
        {
            if (e.IdCdqNavigation == null)
                return null;
            return (e.IdCdqNavigation.Prenom + " " + e.IdCdqNavigation.Nom).Trim();
        }

        [HttpPost]
        public async Task createEntree(CreateEntreeDTO dto)
        {
            dto.Actif = true;
            await _entreeService.CreateEntree(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEntree(Guid id)
        {
            var entree = await _entreeService.GetEntreeById(id);
            if (entree == null)
                return NotFound();

            if (await _entreeService.EstUtilisee(id))
                return BadRequest("Impossible de supprimer cette entrée : elle a déjà été auditée. Vous pouvez la désactiver sinon.");

            await _entreeService.DeleteEntree(entree);
            return Ok();
        }
    }
}
