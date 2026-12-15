using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Mvc;
using Audit.Server.Entities;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UtilisateursController : Controller
    {
        private readonly UtilisateurSrv _utilisateurSrv;
            
        public UtilisateursController(UtilisateurSrv utilisateurSrv)
        {
            _utilisateurSrv = utilisateurSrv;
        }

        [HttpGet("all")]
        public async Task<List<UtilisateurDTO>> Utilisateurs()
        {
            var users = await _utilisateurSrv.getAllUtilisateurs();
            return users;
        }

        [HttpPost]
        public async Task<IActionResult> addUtilisateur(UtilisateurDTO user)
        {
            var refus = await RefusAuditeur(null, user.Role);
            if (refus is not null)
                return refus;

            await _utilisateurSrv.addUtilisateur(user);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> editUtilisateur(Guid id, UtilisateurDTO user)
        {
            var existant = await _utilisateurSrv.GetById(id);
            if (existant is null)
                return NotFound();

            var refus = await RefusAuditeur(existant, user.Role);
            if (refus is not null)
                return refus;

            user.Id = id;
            return await _utilisateurSrv.editUtilisateur(user) ? Ok() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteUtilisateur(Guid id)
        {
            var user = await _utilisateurSrv.GetById(id);
            if (user is null)
                return NotFound();

            var refus = await RefusAuditeur(user, null);
            if (refus is not null)
                return refus;

            // ... la suite ne change pas (EstUtilise, suppression)

            if (await _utilisateurSrv.EstUtilise(id))
                return BadRequest("Impossible de supprimer cet utilisateur : il est lié à des audits ou à des entrées. Vous pouvez le désactiver.");

            await _utilisateurSrv.deleteUtilisateur(user);
            return Ok();
        }

        [HttpGet("moi")]
        [AutoriseAgent]
        public async Task<ActionResult<UtilisateurDTO>> Moi()
        {
            var u = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (u is null)
                return NotFound();

            return new UtilisateurDTO
            {
                Id = u.Id,
                Nom = u.Nom,
                Prenom = u.Prenom,
                Email = u.Email,
                Role = u.Role,
                Actif = u.Actif
            };
        }

        private async Task<IActionResult?> RefusAuditeur(Utilisateur? cible, string? nouveauRole)
        {
            var moi = await _utilisateurSrv.GetUtilisateurConnecte(User);
            if (moi?.Role != Roles.Auditeur)
                return null;

            if (cible is not null && cible.Id == moi.Id)
                return StatusCode(403, "Vous ne pouvez pas modifier votre propre profil.");
            if (cible?.Role == Roles.Admin)
                return StatusCode(403, "Seul un administrateur peut modifier le profil d'un administrateur.");
            if (nouveauRole == Roles.Admin)
                return StatusCode(403, "Seul un administrateur peut donner le rôle Administrateur.");
            return null;
        }
    }
}
