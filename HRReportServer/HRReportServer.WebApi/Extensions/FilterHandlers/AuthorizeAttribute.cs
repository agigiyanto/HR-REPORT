using HRReportServer.Business.Models.DTO.Administration;
using HRReportServer.Business.RequestHandlers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HRReportServer.WebApi.Extensions.FilterHandlers;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();

        if (allowAnonymous)
            return;

        var user = context?.HttpContext?.Items["User"] as AuthenticateUserDTO;
        if (user == null)
        {
            context.Result = new JsonResult(
                new ResponseNotification(false,
                    StatusCodes.Status401Unauthorized, "Unauthorized",
                    null
                )
            );
        }
    }
}