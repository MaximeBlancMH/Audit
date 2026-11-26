using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Mvc;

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
        public async Task addUtilisateur(UtilisateurDTO user)
        {
            await _utilisateurSrv.addUtilisateur(user);
        }

        [HttpPut("{id}")]
        public async Task editUtilisateur(UtilisateurDTO user)
        {
            await _utilisateurSrv.editUtilisateur(user);
        }

        [HttpDelete("{id}")]
        public async Task deleteUtilisateur(Guid id)
        {
            await _utilisateurSrv.deleteUtilisateur(id);
        }
    }
}
