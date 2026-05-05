using HRReportServer.Business.RequestHandlers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HRReportServer.WebApi.Extensions.FilterHandlers;

public class ValidateModelStateAttribute : ActionFilterAttribute
{
    public ValidateModelStateAttribute()
    {
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            context.Result = new JsonResult(
                new ResponseNotification(false,
                    StatusCodes.Status400BadRequest, "Bad Request",
                    context.ModelState
                )
            );
        }
    }
}