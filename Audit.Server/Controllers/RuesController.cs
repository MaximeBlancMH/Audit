using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RuesController : Controller
    {
        private readonly RueSrv _rueSrv;

        public RuesController(RueSrv rueSrv)
        {
            _rueSrv = rueSrv;
        }

        [HttpGet("all")]
        public async Task<List<RueDTO>> Rues()
        {
            List<RueDTO> rues = await _rueSrv.getAllRues();
            return rues;
        }

        [HttpGet("{id}")]
        public async Task<RueDTO> Rue(Guid id)
        {
            RueDTO rue = new RueDTO();
            return rue;
        }

        [HttpPost]
        public async Task<RueDTO> CreateRue(RueDTO rueDTO)
        {
            await _rueSrv.createRue(rueDTO);
            return rueDTO;
        }

        [HttpPut("{id}")]
        public async Task<RueDTO> EditRue(Guid id, RueDTO rueDTO)
        {
            await _rueSrv.editRue(rueDTO);
            return rueDTO;
        }

        [HttpDelete("{id}")]
        public async Task DeleteRue(Guid id)
        {
            var rue = await _rueSrv.getRueById(id);
            if (rue != null)
            {
                if(rue.Entrees.Count > 0)
                {
                    throw new Exception("Impossible de supprimer cette rue car elle est associée à des entrées.");
                }
                _rueSrv.deleteRue(rue);
            }
        }
    }
}
