using Audit.Server.Services;
using Audit.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Audit.Server
{
    [AttributeUsage(AttributeTargets.Method)]
    public class AutoriseAgentAttribute : Attribute { }

    public class RefuserAgentsFiltre : IAsyncActionFilter
    {
        private readonly UtilisateurSrv _utilisateurSrv;

        public RefuserAgentsFiltre(UtilisateurSrv utilisateurSrv)
        {
            _utilisateurSrv = utilisateurSrv;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            bool autorise = context.ActionDescriptor.EndpointMetadata.OfType<AutoriseAgentAttribute>().Any();
            if (!autorise)
            {
                var moi = await _utilisateurSrv.GetUtilisateurConnecte(context.HttpContext.User);
                if (moi is null)
                {
                    context.Result = new ObjectResult("Votre compte n'est pas déclaré dans l'application. Veuillez contacter votre administrateur.") { StatusCode = 403 };
                    return;
                }
                if (moi.Role == Roles.Agent)
                {
                    context.Result = new ForbidResult();
                    return;
                }
            }
            await next();
        }
    }
}