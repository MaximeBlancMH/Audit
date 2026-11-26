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
            
        public EntreesController(EntreeSrv entreeService)
        {
            _entreeService = entreeService;
        }

        [HttpGet("all")]
        public async Task<List<EntreesDTO>> Entrees()
        {
            List<Entree> entrees = await _entreeService.GetAllAsync();
            List<EntreesDTO> dtos = new List<EntreesDTO>();

            foreach(var e in entrees)
            {
                EntreesDTO eDto = new EntreesDTO();
                eDto.Id = e.Id;
                eDto.IdQuartier = e.IdQuartier;
                eDto.IdRue = e.IdRue;
                eDto.Quartier = e.IdQuartierNavigation.Nom;
                eDto.Rue = e.IdRueNavigation.Nom;
                eDto.Numero = e.Numero;
                eDto.Actif = e.Actif;
                eDto.IdCdq = e.IdCdq;
                eDto.Agent = NomCdq(e);
                dtos.Add(eDto);
            }

            return dtos;
        }

        [HttpPut("{id}")]
        public async Task UpdateEntree(Guid id, EntreesDTO dto)
        {
            await _entreeService.UpdateEntree(id, dto);
        }

        [HttpGet]
        public async Task<List<EntreesDTO>> AuditsEntree()
        {
            List<Entree> entrees = await _entreeService.GetAllAsync();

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
                List<Tuple<int, double>> means = await _entreeService.GetMeanAudits(e.Id, DateTime.Now.Year.ToString());

                double totalMean = 0;
                foreach (var mean in means)
                {
                    switch(mean.Item1)
                    {
                        case 1:
                            eDto.Premier_Audit = mean.Item2;
                            break;
                        case 2:
                            eDto.Deuxieme_Audit = mean.Item2;
                            break;
                        case 3:
                            eDto.Troisieme_Audit = mean.Item2;
                            break;
                        case 4:
                            eDto.Quatrieme_Audit = mean.Item2;
                            break;
                    }

                    totalMean += mean.Item2;
                }
                eDto.Moyenne = means.Count > 0 ? totalMean / means.Count : 0;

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
            if (!dto.Actif)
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
