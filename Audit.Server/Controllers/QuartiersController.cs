using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuartiersController : Controller
    {
        private readonly QuartierSrv _quartierSrv;

        public QuartiersController(QuartierSrv quartierSrv)
        {
            _quartierSrv = quartierSrv;
        }

        [HttpGet("all")]
        public async Task<List<QuartierDTO>> Quartiers()
        {
            List<QuartierDTO> quartiers = await _quartierSrv.getAllQuartiers();
            return quartiers;
        }

        [HttpPost]
        public async Task<QuartierDTO> CreateQuartier(QuartierDTO quartierDTO)
        {
            await _quartierSrv.createQuartier(quartierDTO);
            return quartierDTO;
        }

        [HttpPut("{id}")]
        public async Task<QuartierDTO> EditQuartier(Guid id, QuartierDTO quartierDTO)
        {
            await _quartierSrv.editQuartier(quartierDTO);
            return quartierDTO;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuartier(Guid id)
        {
            var quartier = await _quartierSrv.getQuartierById(id);
            if (quartier == null)
                return NotFound();

            if (await _quartierSrv.estUtilise(id))
                return BadRequest("Impossible de supprimer ce quartier : il est associé à des entrées.");

            await _quartierSrv.deleteQuartier(quartier);
            return Ok();
        }
    }
}
