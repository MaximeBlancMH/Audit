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
        public async Task<IActionResult> DeleteRue(Guid id)
        {
            var rue = await _rueSrv.getRueById(id);
            if (rue == null)
                return NotFound();

            if (await _rueSrv.estUtilise(id))
                return BadRequest("Impossible de supprimer cette rue : elle est associée à des entrées.");

            await _rueSrv.deleteRue(rue);
            return Ok();
        }
    }
}
