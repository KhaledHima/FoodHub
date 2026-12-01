using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FoodHub.Filters
{
    public class ActionTimingFilter : IAsyncActionFilter
    {
        private readonly ILogger<ActionTimingFilter> _logger;

        public ActionTimingFilter(ILogger<ActionTimingFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();
            var executed = await next();
            stopwatch.Stop();

            var action = context.ActionDescriptor.DisplayName ?? context.ActionDescriptor.Id;
            var milliseconds = stopwatch.ElapsedMilliseconds;
            context.HttpContext.Response.Headers["X-Action-Ms"] = milliseconds.ToString();

            if (executed.Exception is not null && !executed.ExceptionHandled)
            {
                _logger.LogWarning("{Action} threw after {Ms} ms", action, milliseconds);
            }
            else if (milliseconds > 500)
            {
                _logger.LogWarning("SLOW action {Action} took {Ms} ms", action, milliseconds);
            }
            else
            {
                _logger.LogInformation("{Action} took {Ms} ms", action, milliseconds);
            }
        }
    }
}
