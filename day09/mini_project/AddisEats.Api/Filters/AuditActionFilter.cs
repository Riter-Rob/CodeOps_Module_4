using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var actionName = context.ActionDescriptor.DisplayName;
        var argCount = context.ActionArguments.Count;
        _logger.LogInformation("Action executing: {Action} with {ArgCount} argument(s)", actionName, argCount);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            _logger.LogInformation("Action executed: returned HTTP {StatusCode}", objectResult.StatusCode);
        }
    }
}
