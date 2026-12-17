using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditsController : Controller
    {
        private readonly AuditEntreeSrv _auditSrv;
        private readonly UtilisateurSrv _utilisateurSrv;
        private readonly MailSrv _mailSrv;
        private readonly ILogger<AuditsController> _logger;

        public AuditsController(AuditEntreeSrv auditSrv, UtilisateurSrv utilisateurSrv, MailSrv mailSrv, ILogger<AuditsController> logger)
        {
            _auditSrv = auditSrv;
            _utilisateurSrv = utilisateurSrv;
            _mailSrv = mailSrv;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuditDTO>> GetAudit(Guid id)
        {
            var audit = await _auditSrv.GetAuditById(id);
            if (audit == null)
                return NotFound();
            return audit;
        }

        [HttpPost]
        public async Task<IActionResult> SaveAudit(AuditDTO audit)
        {

            if (User.GetObjectId() is null)
                return Unauthorized();

            var auditeur = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (auditeur is null)
                return BadRequest("Votre compte n'est pas enregistré dans l'application.");
            Guid idAuditeur = auditeur.Id;

            if (audit.Id != Guid.Empty && await _auditSrv.Existe(audit.Id))
                return Ok();

            var campagne = await _auditSrv.GetNextCampagne(audit.IdEntree, audit.Date.Year);
            if (campagne is null)
                return BadRequest($"Les 4 audits de {audit.Date.Year} ont déjà été réalisés pour cette entrée.");

            audit.IdCampagne = campagne.Id;

            Guid idAudit;
            try
            {
                idAudit = await _auditSrv.SaveAudit(audit, idAuditeur);
            }
            catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
            {
                return Conflict("Un audit est déjà enregistré pour cette entrée et cette campagne.");
            }

            if (audit.EnvoyerMail)
            {
                try
                {
                    await _mailSrv.EnvoyerCompteRendu(idAudit);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Échec de l'envoi du mail pour l'audit {IdAudit}", idAudit);
                }
            }

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAudit(Guid id, AuditDTO audit)
        {
            if (id != audit.Id)
                return BadRequest("L'ID de l'audit ne correspond pas à l'ID fourni.");
            var existingAudit = await _auditSrv.GetAuditById(id);
            if (existingAudit is null)
                return NotFound();
            var auditeur = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (auditeur is null)
                return BadRequest("Votre compte n'est pas enregistré dans l'application.");
            Guid idAuditeur = auditeur.Id;
            if (existingAudit.IdAuditeur != idAuditeur && auditeur.Role != Roles.Admin)
                return Forbid();
            bool updated = await _auditSrv.EditAudit(id, audit);
            if (!updated)
                return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAudit(Guid id)
        {
            var existingAudit = await _auditSrv.GetAuditById(id);
            if (existingAudit is null)
                return NotFound();
            var auditeur = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (auditeur is null)
                return BadRequest("Votre compte n'est pas enregistré dans l'application.");
            Guid idAuditeur = auditeur.Id;
            if (existingAudit.IdAuditeur != idAuditeur && auditeur.Role != Roles.Admin)
                return Forbid();
            bool deleted = await _auditSrv.DeleteAudit(id);
            if (!deleted)
                return NotFound();
            return Ok();
        }

        [HttpGet("campagne/{idEntree}/suivante")]
        public async Task<ActionResult<CampagneDTO>> GetNextCampagne(Guid idEntree)
        {
            var campagne = await _auditSrv.GetNextCampagne(idEntree);
            return campagne is null ? NotFound("Les 4 audits ont été réalisés pour cette année") : Ok(campagne);
        }

        [HttpGet("annees")]
        [AutoriseAgent]
        public async Task<List<int>> GetAnnees()
        {
            return await _auditSrv.GetAnnees();
        }

        [HttpGet("agents")]
        public async Task<List<MoyenneAgentDTO>> GetMoyennesAgents([FromQuery] int annee)
        {
            return await _auditSrv.GetMoyennesAgents(annee);
        }

        [HttpPost("{id}/renvoyer")]
        public async Task<IActionResult> RenvoyerMail(Guid id)
        {
            var moi = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (moi is null)
                return BadRequest("Votre compte n'est pas enregistré dans l'application.");

            var audit = await _auditSrv.GetAuditById(id);
            if (audit is null)
                return NotFound();

            if (moi.Role != Roles.Admin && moi.Id != audit.IdAuditeur)
                return Forbid();

            try
            {
                if (!await _mailSrv.EnvoyerCompteRendu(id))
                    return BadRequest("L'agent observé n'a pas d'adresse mail.");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Échec du renvoi du mail pour l'audit {IdAudit}", id);
                return StatusCode(502, "L'envoi du mail a échoué.");
            }

            return Ok();
        }
    }
}
