using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Audit.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditsController : Controller
    {
        private readonly AuditEntreeSrv _auditSrv;

        public AuditsController(AuditEntreeSrv auditSrv)
        {
            _auditSrv = auditSrv;
        }

        [HttpGet]
        public async Task<List<AuditDTO>> Index()
        {
            return await _auditSrv.GetAllAsync();
        }

        [HttpPost]
        public async Task SaveAudit(AuditDTO audit)
        {
            await _auditSrv.SaveAudit(audit);
        }

        // GET: AuditController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AuditController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AuditController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AuditController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AuditController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AuditController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [HttpGet("campagne/{idEntree}/suivante")]
        public async Task<ActionResult<CampagneDTO>> GetNextCampagne(Guid idEntree)
        {
            var campagne = await _auditSrv.GetNextCampagne(idEntree);
            return campagne is null ? NotFound("Les 4 audits ont été réalisés pour cette année") : Ok(campagne);
        }
    }
}
