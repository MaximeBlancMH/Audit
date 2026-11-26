using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartiesController : Controller
    {
        private readonly PartieSrv _partieSrv;
        private readonly SousPartieSrv _sousPartieSrv;

        public PartiesController(PartieSrv partieSrv, SousPartieSrv sousPartieSrv)
        {
            _partieSrv = partieSrv;
            _sousPartieSrv = sousPartieSrv;
        }

        [HttpGet("all")]
        public async Task<List<PartieDTO>> Parties()
        {
            List<PartieDTO> parties = await _partieSrv.getAllParties();
            return parties;
        }

        [HttpGet("{id}")]
        public async Task<PartieDTO> Partie(Guid id)
        {
            PartieDTO partie = new PartieDTO();
            return partie;
        }

        [HttpPost]
        public async Task<PartieDTO> CreatePartie(PartieDTO partieDTO)
        {
            await _partieSrv.createPartie(partieDTO);
            return partieDTO;
        }

        [HttpPost("sousparties")]
        public async Task<SousPartieDTO> CreateSousPartie(SousPartieDTO sousPartieDTO)
        {
            await _sousPartieSrv.addSousPartie(sousPartieDTO);
            return sousPartieDTO;
        }

        [HttpPut("{id}")]
        public async Task<PartieDTO> EditPartie(Guid id, PartieDTO partieDTO)
        {
            partieDTO.Id = id;
            await _partieSrv.editPartie(partieDTO);
            return partieDTO;
        }

        [HttpPut("{id}/sousparties/{idSsPartie}")]
        public async Task<SousPartieDTO> EditSousPartie(Guid id, Guid idSsPartie, SousPartieDTO partieDTO)
        {
            partieDTO.Id = idSsPartie;
            partieDTO.IdPartie = id;
            await _sousPartieSrv.editSousPartie(partieDTO);
            return partieDTO;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePartie(Guid id)
        {
            var partie = await _partieSrv.getPartieById(id);
            if (partie != null)
            {
                if (await _partieSrv.estUtilisee(id))
                {
                    return BadRequest("Impossible de supprimer cette partie car elle est utilisée dans des audits. Vous pouvez la désactiver plutôt.");
                }
                await _partieSrv.deletePartie(partie);
                return Ok();
            }
            return NotFound();
        }

        [HttpDelete("sousparties/{idSsPartie}")]
        public async Task<IActionResult> DeleteSousPartie(Guid idSsPartie)
        {
            var partie = await _sousPartieSrv.getSousPartieById(idSsPartie);
            if (partie != null)
            {
                if (await _sousPartieSrv.estUtilisee(partie))
                {
                    return BadRequest("Impossible de supprimer cette sous-partie car elle est associée à des audits.");
                }
                await _sousPartieSrv.deleteSousPartie(partie);
                return Ok();
            }
            return NotFound();
        }
    }
}
