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

        [HttpGet("{id}")]
        public async Task<QuartierDTO> Quartier(Guid id)
        {
            QuartierDTO quartier = new QuartierDTO();
            return quartier;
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
        public async Task DeleteQuartier(Guid id)
        {
            var quartier = await _quartierSrv.getQuartierById(id);
            if (quartier != null)
            {
                if(quartier.Entrees.Count > 0)
                {
                    throw new Exception("Impossible de supprimer cette quartier car elle est associée à des entrées.");
                }
                _quartierSrv.deleteQuartier(quartier);
            }
        }
    }
}
